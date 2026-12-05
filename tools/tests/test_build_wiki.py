"""The publisher's own tests: a fake repository in, a wiki tree out.

Every assertion is about a property the wiki reader would notice -- a page in
the wrong channel, a link that 404s, a banner naming the wrong version, a
sidebar that omits an archive. The fixtures are built in tmp_path rather than
read from the repository, so these do not fail when a guide is renamed.

The one exception is the link sweep at the end, which builds the repository's
own docs/ and is meant to fail when a guide is renamed and a link is not: the
flat `{channel}-{stem}` names a reader clicks exist nowhere else, so nothing
upstream of the generated tree can see that one of them 404s (#257).
"""
import json
import re
import sys
from pathlib import Path

import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

import build_wiki  # noqa: E402

REPO = Path(__file__).resolve().parents[2]

# Deliberately wider than build_wiki.LINK, which matches only the `.md` targets it
# has to rewrite: what ships broken is what it declined to rewrite (#257).
WIKI_LINK = re.compile(r"\[[^\]]*\]\((?P<target>[^)\s]+)\)")

OFF_WIKI = ("http://", "https://", "mailto:", "#")


def broken_links(out: Path) -> list[str]:
    """Every link in a built tree naming a page that tree does not hold.

    Asked here rather than of docs/ because the two trees answer differently: a
    repository-relative target that resolves on disk still 404s on the wiki
    unless wiki-map.json publishes it, and the rewritten name it publishes
    under is not a path anyone can check upstream.
    """
    held = {page.stem for page in out.glob("*.md")}
    found: list[str] = []
    for page in sorted(out.glob("*.md")):
        for match in WIKI_LINK.finditer(page.read_text(encoding="utf-8")):
            target = match.group("target")
            if target.startswith(OFF_WIKI):
                continue
            if target.split("#", 1)[0] not in held:
                found.append(f"{page.name}: {target}")
    return found


MAP = {
    "root": ["docs/equivalence.md"],
    "packages": {
        "Lodestar.Text": {
            "wiki": "Text",
            "pages": ["docs/guides/quickstart.md", "docs/reference/text/*.md"],
            "covered": {},
        }
    },
}


def make_repo(tmp_path: Path) -> Path:
    repo = tmp_path / "repo"
    (repo / "docs" / "guides").mkdir(parents=True)
    (repo / "docs" / "reference" / "text").mkdir(parents=True)
    (repo / "docs" / "equivalence.md").write_text("# Equivalence\n", encoding="utf-8")
    (repo / "docs" / "guides" / "quickstart.md").write_text(
        "# Quickstart\n\nSee [distances](../reference/text/distances.md) and "
        "[the table](../equivalence.md).\n",
        encoding="utf-8",
    )
    (repo / "docs" / "reference" / "text" / "distances.md").write_text(
        "# Distances\n", encoding="utf-8"
    )
    (repo / "docs" / "wiki-map.json").write_text(json.dumps(MAP), encoding="utf-8")
    return repo


def test_a_live_page_is_named_for_its_channel(tmp_path):
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    build_wiki.build(repo, out, MAP, released={"Lodestar.Text": "0.3.0"})

    assert (out / "Text-quickstart.md").exists()
    assert (out / "Text-distances.md").exists()
    assert (out / "equivalence.md").exists()
    # Nothing nests: a subdirectory is storage the reader cannot name.
    assert not any(child.is_dir() for child in out.iterdir())


def test_an_archived_page_carries_the_version_in_its_name(tmp_path):
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    build_wiki.build(
        repo, out, MAP, released={"Lodestar.Text": "0.3.0"},
        archive=("Lodestar.Text", "0.4.0"),
    )

    assert (out / "Text-0.4.0-distances.md").exists()
    assert (out / "Text-0.4.0-quickstart.md").exists()


def test_a_released_version_the_wiki_does_not_hold_is_reported(tmp_path):
    """The check that would have caught #199: three tags pushed, one archive written."""
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    build_wiki.build(repo, out, MAP, released={"Lodestar.Text": "0.3.0"})

    assert build_wiki.missing_archives(out, MAP, {"Lodestar.Text": "0.3.0"}) == [
        ("Lodestar.Text", "0.3.0")
    ]


def test_an_archive_the_wiki_already_holds_is_not_reported(tmp_path):
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    build_wiki.build(
        repo, out, MAP, released={"Lodestar.Text": "0.4.0"},
        archive=("Lodestar.Text", "0.4.0"),
    )

    assert build_wiki.missing_archives(out, MAP, {"Lodestar.Text": "0.4.0"}) == []


def test_a_package_with_no_release_is_not_reported(tmp_path):
    """`released` omits a package that has never shipped, and nothing is owed for it."""
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    build_wiki.build(repo, out, MAP, released={})

    assert build_wiki.missing_archives(out, MAP, {}) == []


def test_an_archived_page_links_to_its_own_frozen_counterpart(tmp_path):
    """The whole point of an archive: one click must not land on what main says today."""
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    build_wiki.build(
        repo, out, MAP, released={"Lodestar.Text": "0.3.0"},
        archive=("Lodestar.Text", "0.4.0"),
    )

    frozen = (out / "Text-0.4.0-quickstart.md").read_text(encoding="utf-8")
    assert "(Text-0.4.0-distances)" in frozen
    assert "(Text-distances)" not in frozen


def test_an_archived_page_leaves_another_package_and_the_root_pages_alone(tmp_path):
    """Only the named package is frozen, so only its links move."""
    repo = make_repo(tmp_path)
    (repo / "docs" / "guides" / "embeddings.md").write_text("# Embeddings\n", encoding="utf-8")
    (repo / "docs" / "guides" / "quickstart.md").write_text(
        "# Quickstart\n\nSee [distances](../reference/text/distances.md), "
        "[embeddings](embeddings.md) and [the table](../equivalence.md).\n",
        encoding="utf-8",
    )
    mapping = json.loads(json.dumps(MAP))
    mapping["packages"]["Lodestar.Embeddings"] = {
        "wiki": "Embeddings",
        "pages": ["docs/guides/embeddings.md"],
        "covered": {},
    }
    out = tmp_path / "wiki"
    build_wiki.build(
        repo, out, mapping, released={"Lodestar.Text": "0.3.0"},
        archive=("Lodestar.Text", "0.4.0"),
    )

    frozen = (out / "Text-0.4.0-quickstart.md").read_text(encoding="utf-8")
    assert "(Embeddings-embeddings)" in frozen
    assert "(equivalence)" in frozen


def test_an_archived_page_says_which_version_it_is(tmp_path):
    """Nothing else on the page does: its name is in the URL, not in the text."""
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    build_wiki.build(
        repo, out, MAP, released={"Lodestar.Text": "0.3.0"},
        archive=("Lodestar.Text", "0.4.0"),
    )

    frozen = (out / "Text-0.4.0-distances.md").read_text(encoding="utf-8")
    assert frozen.startswith("> **Lodestar.Text 0.4.0.**")
    # The live channel, so a reader can leave the archive deliberately.
    assert "(Text)" in frozen


def test_an_archive_run_leaves_the_sidebar_and_the_banner_naming_the_new_version(tmp_path):
    """A release tag is the one moment the generated banner could go stale."""
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    build_wiki.build(repo, out, MAP, released={"Lodestar.Text": "0.3.0"})

    build_wiki.build(
        repo, out, MAP, released={"Lodestar.Text": "0.4.0"},
        archive=("Lodestar.Text", "0.4.0"),
    )

    sidebar = (out / "_Sidebar.md").read_text(encoding="utf-8")
    assert "[0.4.0](Text-0.4.0-quickstart)" in sidebar
    assert "0.4.0" in (out / "Home.md").read_text(encoding="utf-8")
    live = (out / "Text-quickstart.md").read_text(encoding="utf-8")
    assert live.startswith("> **Development build.**")
    assert "(Text-0.4.0-quickstart)" in live


def test_a_package_with_no_pages_yet_is_named_on_home_without_a_link(tmp_path):
    """`[Metrics](Metrics)` was a 404: a glob that matches nothing has no landing page."""
    repo = make_repo(tmp_path)
    mapping = json.loads(json.dumps(MAP))
    mapping["packages"]["Lodestar.Metrics"] = {
        "wiki": "Metrics",
        "pages": ["docs/reference/metrics/*.md"],
        "covered": {},
    }
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, mapping, released={"Lodestar.Metrics": "0.3.0"})

    home = (out / "Home.md").read_text(encoding="utf-8")
    assert "`Lodestar.Metrics`" in home
    assert "[Metrics](Metrics)" not in home
    # The sidebar already skipped the channel; Home now agrees that there is nothing to link.
    assert "Metrics" not in (out / "_Sidebar.md").read_text(encoding="utf-8")
    # A package with neither a covered namespace nor a guide gets no entry page either --
    # one linking nothing would not be navigation, so there is nothing for Home to point at.
    assert not (out / "Metrics.md").exists()


def test_a_package_entry_page_links_every_covered_namespace_and_guide(tmp_path):
    repo = make_repo(tmp_path)
    mapping = json.loads(json.dumps(MAP))
    mapping["packages"]["Lodestar.Text"]["covered"] = {
        "Lodestar.Text.Distances": "docs/reference/text/distances.md",
    }
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, mapping, released={"Lodestar.Text": "0.3.0"})

    entry = (out / "Text.md").read_text(encoding="utf-8")
    # Both link texts are the pages' own H1s, read off the page rather than guessed
    # from a file name or a namespace.
    assert "- [Distances](Text-distances)\n" in entry
    assert "[Quickstart](Text-quickstart)" in entry
    # The guides come first: they are where a reader new to the package starts.
    assert entry.index("## Start here") < entry.index("## Namespaces")


def test_a_namespace_split_over_several_pages_gets_a_row_each(tmp_path):
    """Lodestar.Metrics' shape: one namespace, two documents, two rows a reader can tell apart.

    Each row carries its page's H1, which is what tells them apart: the namespace
    and the file stem, `Lodestar.Metrics — classification`, did not say what either held.
    """
    repo = make_repo(tmp_path)
    (repo / "docs" / "reference" / "text" / "similarity.md").write_text(
        "# Similarity\n", encoding="utf-8"
    )
    mapping = json.loads(json.dumps(MAP))
    mapping["packages"]["Lodestar.Text"]["covered"] = {
        "Lodestar.Text.Distances": [
            "docs/reference/text/distances.md",
            "docs/reference/text/similarity.md",
        ],
    }
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, mapping, released={"Lodestar.Text": "0.3.0"})

    entry = (out / "Text.md").read_text(encoding="utf-8")
    assert "[Distances](Text-distances)" in entry
    assert "[Similarity](Text-similarity)" in entry
    assert "Lodestar.Text.Distances" not in entry


def test_a_hub_row_describes_its_namespace_with_the_page_s_first_sentence(tmp_path):
    repo = make_repo(tmp_path)
    (repo / "docs" / "reference" / "text" / "distances.md").write_text(
        "# Distances — `Lodestar.Text.Distances`\n\n"
        "How far apart are two strings, at `jellyfish` 1.2.1 parity? A second sentence.\n",
        encoding="utf-8",
    )
    mapping = json.loads(json.dumps(MAP))
    mapping["packages"]["Lodestar.Text"]["covered"] = {
        "Lodestar.Text.Distances": "docs/reference/text/distances",
    }
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, mapping, released={})

    entry = (out / "Text.md").read_text(encoding="utf-8")
    # The version's dots sit in a code span and do not end the sentence; the `?` does.
    assert (
        "- [Distances — `Lodestar.Text.Distances`](Text-distances) — "
        "How far apart are two strings, at `jellyfish` 1.2.1 parity?\n"
    ) in entry
    assert "A second sentence" not in entry


def test_a_lead_sentence_does_not_end_inside_a_link():
    body = "# Title\n\nOne type, [`A.B`](a.b.md). Then more.\n"

    assert build_wiki.lead_sentence(body) == "One type, [`A.B`](a.b.md)."


def test_a_lead_sentence_skips_a_table_and_a_fence_before_the_first_paragraph():
    body = "# Title\n\n| a |\n| - |\n\n```csharp\nx. y\n```\n\nThe lead. Not this.\n"

    assert build_wiki.lead_sentence(body) == "The lead."


def test_a_lead_sentence_skips_a_badge_line_before_the_first_paragraph():
    body = "# Title\n\n[![Pkg on NuGet](https://img.shields.io/nuget/v/Pkg)](https://x)\n\nThe lead. Not this.\n"

    assert build_wiki.lead_sentence(body) == "The lead."


def test_a_guide_that_is_also_a_covered_page_is_listed_once(tmp_path):
    """`docs/reference/stats.md` is both, and the Stats hub listed it under both headings."""
    repo = make_repo(tmp_path)
    mapping = json.loads(json.dumps(MAP))
    mapping["packages"]["Lodestar.Text"]["pages"] = [
        "docs/guides/quickstart.md", "docs/reference/text/distances.md", "docs/reference/text/*.md",
    ]
    mapping["packages"]["Lodestar.Text"]["covered"] = {
        "Lodestar.Text": ["docs/reference/text/distances.md"],
    }
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, mapping, released={})

    assert (out / "Text.md").read_text(encoding="utf-8").count("(Text-distances)") == 1


def test_a_namespace_page_whose_title_names_another_namespace_is_refused(tmp_path):
    """The hub would tell the reader one namespace and link the page of another."""
    repo = make_repo(tmp_path)
    (repo / "docs" / "reference" / "text" / "distances.md").write_text(
        "# Distances — `Lodestar.Text`\n", encoding="utf-8"
    )
    mapping = json.loads(json.dumps(MAP))
    mapping["packages"]["Lodestar.Text"]["covered"] = {
        "Lodestar.Text.Distances": "docs/reference/text/distances",
    }

    with pytest.raises(build_wiki.MapError, match="Lodestar.Text.Distances"):
        build_wiki.build(repo, tmp_path / "wiki", mapping, released={})


def test_an_archive_of_a_tag_cut_before_the_title_check_still_builds(tmp_path):
    """The workflow catches a missing archive up from its own tag, whose titles may predate the check."""
    repo = make_repo(tmp_path)
    (repo / "docs" / "reference" / "text" / "distances.md").write_text(
        "# Distances — `Lodestar.Text`\n", encoding="utf-8"
    )
    mapping = json.loads(json.dumps(MAP))
    mapping["packages"]["Lodestar.Text"]["covered"] = {
        "Lodestar.Text.Distances": "docs/reference/text/distances",
        "Lodestar.Text.Phonetics": "docs/reference/text/phonetics",
    }
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, mapping, released={}, archive=("Lodestar.Text", "0.6.0"))

    assert (out / "Text-0.6.0-distances.md").exists()


def with_a_member(repo: Path) -> dict:
    """The fixture with one member page under the distances namespace, and the hub it needs."""
    (repo / "docs" / "reference" / "text" / "distances").mkdir()
    (repo / "docs" / "reference" / "text" / "distances" / "hamming.md").write_text(
        "# Hamming\n", encoding="utf-8"
    )
    (repo / "docs" / "reference" / "text" / "distances.md").write_text(
        "# Distances — `Lodestar.Text.Distances`\n", encoding="utf-8"
    )
    mapping = json.loads(json.dumps(MAP))
    mapping["packages"]["Lodestar.Text"]["pages"].append("docs/reference/text/*/*.md")
    mapping["packages"]["Lodestar.Text"]["covered"] = {
        "Lodestar.Text.Distances": "docs/reference/text/distances",
    }
    return mapping


def test_a_member_page_says_where_it_sits(tmp_path):
    """A search that lands on a member page must not land on a dead end."""
    repo = make_repo(tmp_path)
    mapping = with_a_member(repo)
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, mapping, released={})

    member = (out / "Text-hamming.md").read_text(encoding="utf-8")
    assert member.startswith("[Home](Home) › [Text](Text) › [Distances](Text-distances)\n\n# Hamming")
    # A namespace page sits directly under its package's hub.
    assert (out / "Text-distances.md").read_text(encoding="utf-8").startswith(
        "[Home](Home) › [Text](Text)\n\n#")


def test_an_archived_member_page_climbs_to_its_frozen_namespace_and_skips_the_hub(tmp_path):
    """An archive has no hub, and a link out of it is the banner's job."""
    repo = make_repo(tmp_path)
    mapping = with_a_member(repo)
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, mapping, released={}, archive=("Lodestar.Text", "0.4.0"))

    member = (out / "Text-0.4.0-hamming.md").read_text(encoding="utf-8")
    assert "[Home](Home) › [Distances](Text-0.4.0-distances)\n" in member
    assert "[Text](Text) ›" not in member


def with_a_home(repo: Path, body: str) -> dict:
    (repo / "docs" / "wiki").mkdir()
    (repo / "docs" / "wiki" / "home.md").write_text(body, encoding="utf-8")
    mapping = json.loads(json.dumps(MAP))
    mapping["home"] = "docs/wiki/home.md"
    return mapping


def test_home_opens_on_the_written_page_and_keeps_the_package_table(tmp_path):
    repo = make_repo(tmp_path)
    mapping = with_a_home(
        repo, "# Lodestar\n\n| Task | Start here |\n| --- | --- |\n"
        "| Compare two strings | [Distances](../reference/text/distances.md) |\n",
    )
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, mapping, released={"Lodestar.Text": "0.3.0"})

    home = (out / "Home.md").read_text(encoding="utf-8")
    assert home.startswith("# Lodestar\n\n| Task | Start here |")
    assert "[Distances](Text-distances)" in home
    assert "| `Lodestar.Text` | 0.3.0 | [Text](Text) |" in home
    assert home.index("Compare two strings") < home.index("## Packages")


def test_a_home_link_to_a_page_the_wiki_does_not_publish_is_refused(tmp_path):
    """A renamed guide breaks the front door here, not as a 404 on the published wiki."""
    repo = make_repo(tmp_path)
    mapping = with_a_home(repo, "# Lodestar\n\nSee [the guide](../guides/renamed.md).\n")

    with pytest.raises(build_wiki.MapError, match="renamed.md"):
        build_wiki.build(repo, tmp_path / "wiki", mapping, released={})


def test_the_sidebar_lists_a_globbed_directory_by_its_index_alone(tmp_path):
    """Seven ADR slugs listed flat were not navigation; their index links them."""
    repo = make_repo(tmp_path)
    (repo / "docs" / "decisions").mkdir()
    (repo / "docs" / "decisions" / "README.md").write_text(
        "# Architecture decision records\n", encoding="utf-8")
    (repo / "docs" / "decisions" / "0001-a-decision.md").write_text("# 0001\n", encoding="utf-8")
    mapping = json.loads(json.dumps(MAP))
    mapping["root"].append("docs/decisions/*.md")
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, mapping, released={})

    sidebar = (out / "_Sidebar.md").read_text(encoding="utf-8")
    assert "- [Architecture decision records](decisions)" in sidebar
    assert "- [Equivalence](equivalence)" in sidebar
    assert "0001-a-decision" not in sidebar
    assert (out / "0001-a-decision.md").exists()


def test_home_links_a_package_to_its_entry_page_not_its_landing_guide(tmp_path):
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, MAP, released={"Lodestar.Text": "0.3.0"})

    home = (out / "Home.md").read_text(encoding="utf-8")
    assert "[Text](Text)" in home
    assert "[Text](Text-quickstart)" not in home


def test_a_stale_entry_page_is_removed_once_the_package_covers_nothing(tmp_path):
    """A page that stops linking anything must not linger and outlive its link."""
    repo = make_repo(tmp_path)
    mapping = json.loads(json.dumps(MAP))
    mapping["packages"]["Lodestar.Text"]["covered"] = {
        "Lodestar.Text.Distances": "docs/reference/text/distances.md",
    }
    out = tmp_path / "wiki"
    build_wiki.build(repo, out, mapping, released={"Lodestar.Text": "0.3.0"})
    assert (out / "Text.md").exists()

    mapping["packages"]["Lodestar.Text"]["pages"] = ["docs/reference/text/*.md"]
    mapping["packages"]["Lodestar.Text"]["covered"] = {}
    build_wiki.build(repo, out, mapping, released={"Lodestar.Text": "0.3.0"})

    assert not (out / "Text.md").exists()


def test_links_are_rewritten_to_flat_wiki_names(tmp_path):
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    build_wiki.build(repo, out, MAP, released={"Lodestar.Text": "0.3.0"})

    text = (out / "Text-quickstart.md").read_text(encoding="utf-8")
    assert "(Text-distances)" in text
    assert "(equivalence)" in text
    assert ".md)" not in text


def test_the_sidebar_links_resolve_and_group_the_archives(tmp_path):
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    out.mkdir()
    (out / "Text-0.3.0-quickstart.md").write_text("# Quickstart\n", encoding="utf-8")

    build_wiki.build(repo, out, MAP, released={"Lodestar.Text": "0.3.0"})

    sidebar = (out / "_Sidebar.md").read_text(encoding="utf-8")
    # The channel points at its entry page, not at its first guide (D10).
    assert "[Text](Text)" in sidebar
    assert "[0.3.0](Text-0.3.0-quickstart)" in sidebar


def test_the_banner_is_written_only_for_a_version_the_wiki_holds(tmp_path):
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    build_wiki.build(repo, out, MAP, released={"Lodestar.Text": "0.3.0"})

    # No Text-0.3.0-* page exists, so a banner would link to a 404.
    assert not (out / "Text-quickstart.md").read_text(encoding="utf-8").startswith(">")


def test_two_pages_that_would_share_a_name_are_refused(tmp_path):
    repo = make_repo(tmp_path)
    (repo / "docs" / "migration").mkdir(parents=True)
    (repo / "docs" / "migration" / "equivalence.md").write_text("# Clash\n", encoding="utf-8")
    mapping = json.loads(json.dumps(MAP))
    mapping["root"].append("docs/migration/equivalence.md")

    with pytest.raises(build_wiki.MapError):
        build_wiki.build(repo, tmp_path / "wiki", mapping, released={})


def test_a_page_declared_in_the_map_but_missing_is_an_error(tmp_path):
    repo = make_repo(tmp_path)
    (repo / "docs" / "guides" / "quickstart.md").unlink()
    out = tmp_path / "wiki"

    with pytest.raises(build_wiki.MapError):
        build_wiki.build(repo, out, MAP, released={"Lodestar.Text": "0.3.0"})


def test_a_map_entry_escaping_the_repository_is_refused(tmp_path):
    """A glob or a literal pattern in wiki-map.json is trusted as data, not as a path."""
    repo = make_repo(tmp_path)
    (tmp_path / "outside.md").write_text("# Outside\n", encoding="utf-8")
    mapping = json.loads(json.dumps(MAP))
    mapping["root"].append("../outside.md")
    out = tmp_path / "wiki"

    with pytest.raises(build_wiki.MapError):
        build_wiki.build(repo, out, mapping, released={"Lodestar.Text": "0.3.0"})


def test_a_page_name_that_would_escape_the_output_directory_is_refused(tmp_path):
    """A channel name feeds every wiki file name -- `..` there must not reach past `out`."""
    repo = make_repo(tmp_path)
    mapping = json.loads(json.dumps(MAP))
    mapping["packages"]["Lodestar.Text"]["wiki"] = "../outside"
    out = tmp_path / "wiki"

    with pytest.raises(build_wiki.MapError):
        build_wiki.build(repo, out, mapping, released={"Lodestar.Text": "0.3.0"})


def test_an_output_directory_whose_parent_is_missing_is_refused(tmp_path):
    """--out names a wiki clone the caller has made, so one level is all this creates."""
    repo = make_repo(tmp_path)

    with pytest.raises(build_wiki.MapError):
        build_wiki.build(
            repo, tmp_path / "no" / "such" / "wiki", MAP, released={"Lodestar.Text": "0.3.0"})


def test_an_index_takes_the_name_of_the_directory_it_indexes(tmp_path):
    """Both docs/decisions/ and docs/migration/ call their index README.md."""
    repo = make_repo(tmp_path)
    for area in ("decisions", "migration"):
        (repo / "docs" / area).mkdir(parents=True)
        (repo / "docs" / area / "README.md").write_text(f"# {area}\n", encoding="utf-8")
    mapping = json.loads(json.dumps(MAP))
    mapping["root"] += ["docs/decisions/*.md", "docs/migration/*.md"]
    out = tmp_path / "wiki"

    build_wiki.build(repo, out, mapping, released={})

    assert (out / "decisions.md").exists()
    assert (out / "migration.md").exists()
    assert not (out / "README.md").exists()


def test_a_guide_added_after_the_tag_does_not_become_the_banner_target(tmp_path):
    """The live banner points into an archive, so it has to resolve against it.

    Reproduces #256: `quickstart` is declared first in the map, so it is what the
    banner named — but the archive below was frozen before that guide existed, and
    a banner naming a page the wiki does not hold is worse than no banner.
    """
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"

    # The archive as it was cut: distances only, no quickstart.
    build_wiki.build(repo, out, MAP, released={}, archive=("Lodestar.Text", "0.2.0"))
    (out / "Text-0.2.0-quickstart.md").unlink()

    build_wiki.build(repo, out, MAP, released={"Lodestar.Text": "0.2.0"})

    banner = "\n".join(
        line for line in (out / "Text-distances.md").read_text(encoding="utf-8").splitlines()
        if line.startswith(">")
    )
    assert "Text-0.2.0-quickstart" not in banner
    assert "Text-0.2.0-distances" in banner
    assert (out / "Text-0.2.0-distances.md").exists()


def test_a_link_the_generated_tree_cannot_answer_is_reported(tmp_path):
    """Both shapes #257 found: a sibling one level off, and a target outside docs/."""
    repo = make_repo(tmp_path)
    (repo / "docs" / "reference" / "text" / "distances.md").write_text(
        "# Distances\n\nSee [the guide](quickstart.md) and "
        "[the licences](../../../THIRD-PARTY-NOTICES.md).\n",
        encoding="utf-8",
    )
    out = tmp_path / "wiki"
    build_wiki.build(repo, out, MAP, released={"Lodestar.Text": "0.3.0"})

    assert broken_links(out) == [
        "Text-distances.md: quickstart.md",
        "Text-distances.md: ../../../THIRD-PARTY-NOTICES.md",
    ]


def test_a_link_that_was_rewritten_is_not_reported(tmp_path):
    """The other half: the sweep must not cry wolf over the names it exists to protect."""
    repo = make_repo(tmp_path)
    out = tmp_path / "wiki"
    build_wiki.build(repo, out, MAP, released={"Lodestar.Text": "0.3.0"})

    assert broken_links(out) == []


def test_no_link_in_the_published_wiki_names_a_page_it_does_not_hold(tmp_path):
    """The repository's own docs/, which is the tree a reader actually clicks (#257).

    Not built from a fixture on purpose: the five 404s this closes were all
    correct-looking in docs/ and only wrong once flattened, so a fixture would
    have gone on passing. Nothing is archived here, so this reads the live
    channels only -- an archive's banner is #256's subject, not this one's.
    """
    out = tmp_path / "wiki"
    mapping = build_wiki.load_map(REPO / "docs" / "wiki-map.json")
    build_wiki.build(REPO, out, mapping, released={})

    broken = broken_links(out)

    assert not broken, "links naming no published page:\n" + "\n".join(broken)


def test_a_published_page_carries_no_yaml_frontmatter(tmp_path):
    """Every ADR carries one since tools/regen_adr_index.py, and docs/decisions/*.md is
    published -- a wiki renders the block as a rule and a paragraph of keys, so
    106 pages would open with their own metadata."""
    page = tmp_path / "0001-a.md"
    page.write_text(
        "---\nstatus: accepted\nsupersedes: []\namends: []\napplies: []\n---\n"
        "# 0001 — A decision\n\nIts body.\n", encoding="utf-8")

    assert build_wiki.page_body(page) == "# 0001 — A decision\n\nIts body.\n"


def test_a_page_without_frontmatter_is_returned_whole(tmp_path):
    page = tmp_path / "guide.md"
    page.write_text("# A guide\n\n---\n\nA rule mid-page stays.\n", encoding="utf-8")

    assert build_wiki.page_body(page) == "# A guide\n\n---\n\nA rule mid-page stays.\n"


def test_the_published_adrs_open_on_their_heading(tmp_path):
    # The real tree, because the fixture above cannot catch a mapping that stops
    # publishing the decisions or a block shape the stripper does not match.
    out = tmp_path / "wiki"
    mapping = build_wiki.load_map(REPO / "docs" / "wiki-map.json")
    build_wiki.build(REPO, out, mapping, released={})

    published = sorted(out.glob("0*.md"))
    assert published, "no ADR reached the wiki, so this asserts nothing"
    for page in published:
        assert "status: accepted" not in page.read_text(encoding="utf-8")
