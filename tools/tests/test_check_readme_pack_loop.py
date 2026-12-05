"""check_readme_pack_loop.py's guard on the command the README calls runnable.

#597: the loop packed nine of the fifteen packages samples/Lodestar.Sample references,
and five of the six missing had been missing for whole lots. samples/NuGet.config maps
Lodestar.* to ./artifacts, so the documented command could not restore -- and nothing
read the loop, which is why it rotted where the six lists something reads did not.
"""

from __future__ import annotations

import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

import check_readme_pack_loop  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]

LOOP = (
    "for p in src/Lodestar.Text src/Lodestar.Fuzzy; do\n"
    '  dotnet pack "$p" -c Release -o ./artifacts\n'
    "done\n"
)


def _readme(monkeypatch, tmp_path, body):
    path = tmp_path / "README.md"
    path.write_text(body, encoding="utf-8")
    monkeypatch.setattr(check_readme_pack_loop, "README", path)
    return path


def _sample(monkeypatch, tmp_path, packages):
    path = tmp_path / "Lodestar.Sample.csproj"
    refs = "\n".join(f'    <PackageReference Include="{p}" Version="1.0.0" />' for p in packages)
    path.write_text(f"<Project>\n  <ItemGroup>\n{refs}\n  </ItemGroup>\n</Project>", encoding="utf-8")
    monkeypatch.setattr(check_readme_pack_loop, "SAMPLE", path)
    return path


def test_the_shipped_readme_packs_what_the_shipped_sample_references():
    assert check_readme_pack_loop.findings() == []


def test_a_package_the_sample_needs_and_the_loop_omits_is_a_finding(monkeypatch, tmp_path):
    _readme(monkeypatch, tmp_path, LOOP)
    _sample(monkeypatch, tmp_path, ["Lodestar.Text", "Lodestar.Fuzzy", "Lodestar.Survival"])

    found = check_readme_pack_loop.findings()

    assert len(found) == 1
    assert "Lodestar.Survival" in found[0]


def test_a_package_the_loop_packs_and_the_sample_ignores_is_a_finding(monkeypatch, tmp_path):
    # The other direction: instructions that pack something the sample never consumes.
    _readme(monkeypatch, tmp_path, LOOP)
    _sample(monkeypatch, tmp_path, ["Lodestar.Text"])

    found = check_readme_pack_loop.findings()

    assert len(found) == 1
    assert "Lodestar.Fuzzy" in found[0]


def test_the_wrapped_form_the_readme_actually_uses_is_read(monkeypatch, tmp_path):
    # The shipped loop is wrapped across five lines with backslash continuations; a
    # regex that only matched one line would pass on a truncated list.
    _readme(
        monkeypatch,
        tmp_path,
        "for p in src/Lodestar.Text \\\n        src/Lodestar.Fuzzy; do\n"
        '  dotnet pack "$p" -c Release -o ./artifacts\ndone\n',
    )
    _sample(monkeypatch, tmp_path, ["Lodestar.Text", "Lodestar.Fuzzy"])

    assert check_readme_pack_loop.findings() == []


def test_no_loop_at_all_is_a_finding(monkeypatch, tmp_path):
    # Not silence: a README this file cannot read is one it cannot vouch for.
    _readme(monkeypatch, tmp_path, "dotnet pack src/Lodestar.Text -c Release\n")
    _sample(monkeypatch, tmp_path, ["Lodestar.Text"])

    found = check_readme_pack_loop.findings()

    assert len(found) == 1
    assert "no `for p in src/Lodestar...; do` loop" in found[0]


def _consumer(monkeypatch, tmp_path, packages, published, deployed=None):
    """A consumer csproj referencing ``packages``, beside a src/ publishing ``published``.

    Its Program.cs expects ``deployed`` packages, by default as many as src/ publishes.
    """
    path = tmp_path / "Lodestar.Net8Consumer.csproj"
    refs = "\n".join(f'    <PackageReference Include="{p}" Version="1.0.0" />' for p in packages)
    path.write_text(f"<Project>\n  <ItemGroup>\n{refs}\n  </ItemGroup>\n</Project>", encoding="utf-8")
    src = tmp_path / "src"
    for package in published:
        (src / package).mkdir(parents=True)
        (src / package / "Version.props").write_text("<Project />", encoding="utf-8")
    program = tmp_path / "Program.cs"
    program.write_text(
        'passed &= Report("Lodestar packages deployed", builds.Count.ToString(), '
        f'"{len(published) if deployed is None else deployed}");\n', encoding="utf-8")
    monkeypatch.setattr(check_readme_pack_loop, "CONSUMER", path)
    monkeypatch.setattr(check_readme_pack_loop, "CONSUMER_PROGRAM", program)
    monkeypatch.setattr(check_readme_pack_loop, "SRC", src)


def test_the_shipped_consumer_references_every_published_package():
    assert check_readme_pack_loop.consumer_findings() == []


def test_a_published_package_the_consumer_omits_is_a_finding(monkeypatch, tmp_path):
    # #1881: the netstandard groups of a package nothing net8 references are judged by nobody.
    _consumer(monkeypatch, tmp_path, ["Lodestar.Text"], ["Lodestar.Text", "Lodestar.Survival"])

    found = check_readme_pack_loop.consumer_findings()

    assert len(found) == 1
    assert "Lodestar.Survival" in found[0]


def test_a_consumer_reference_src_does_not_publish_is_a_finding(monkeypatch, tmp_path):
    _consumer(monkeypatch, tmp_path, ["Lodestar.Text", "Lodestar.Gone"], ["Lodestar.Text"])

    found = check_readme_pack_loop.consumer_findings()

    assert len(found) == 1
    assert "Lodestar.Gone" in found[0]


def test_a_deployed_count_src_does_not_match_is_a_finding(monkeypatch, tmp_path):
    _consumer(monkeypatch, tmp_path, ["Lodestar.Text", "Lodestar.Survival"],
              ["Lodestar.Text", "Lodestar.Survival"], deployed=18)

    found = check_readme_pack_loop.consumer_findings()

    assert len(found) == 1
    assert "expects 18" in found[0] and "publishes 2" in found[0]


def test_a_missing_consumer_program_is_a_finding_not_a_crash(monkeypatch, tmp_path):
    _consumer(monkeypatch, tmp_path, ["Lodestar.Text"], ["Lodestar.Text"])
    (tmp_path / "Program.cs").unlink()

    found = check_readme_pack_loop.consumer_findings()

    assert found == [f"{(tmp_path / 'Program.cs').as_posix()}: missing"]


def test_a_readme_without_its_loop_still_reports_the_consumer(monkeypatch, tmp_path):
    # The early return for a lost loop once dropped every consumer finding beside it.
    _readme(monkeypatch, tmp_path, "dotnet pack src/Lodestar.Text -c Release\n")
    _sample(monkeypatch, tmp_path, ["Lodestar.Text"])
    _consumer(monkeypatch, tmp_path, ["Lodestar.Text"], ["Lodestar.Text", "Lodestar.Survival"])

    found = check_readme_pack_loop.findings()

    assert len(found) == 2
    assert "Lodestar.Survival" in found[0]
    assert "no `for p in src/Lodestar...; do` loop" in found[1]


def test_a_missing_readme_still_reports_the_consumer(monkeypatch, tmp_path):
    monkeypatch.setattr(check_readme_pack_loop, "README", tmp_path / "README.md")
    _sample(monkeypatch, tmp_path, ["Lodestar.Text"])
    _consumer(monkeypatch, tmp_path, ["Lodestar.Text"], ["Lodestar.Text", "Lodestar.Survival"])

    found = check_readme_pack_loop.findings()

    assert len(found) == 2
    assert "Lodestar.Survival" in found[0]
    assert found[1].endswith("README.md: missing")
