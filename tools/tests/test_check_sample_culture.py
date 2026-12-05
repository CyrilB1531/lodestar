"""The guard's own tests, holding the shapes that actually reached this repository.

Issue #205 exists because 88 interpolated holes formatted through CurrentCulture
and nothing caught them for two releases: CA1305 does not reach the syntax, and
the packaging gate checks reachability rather than output. The fixtures below are
the shapes that were really there -- a bare {x:F3}, a call expression carrying a
named argument whose colon is not the format's, and a hole with no specifier at
all -- rather than examples someone invented.

The division of labour is the thing worth pinning: the scan catches holes with a
format specifier, and Program.cs pinning the thread culture catches the rest. A
test for each, because a change that dropped either would still pass the other.
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

import check_sample_culture as guard  # noqa: E402

PROG = "check_sample_culture.py"
SAMPLE = "samples/Lodestar.Sample"
ENTRY_POINT = f"{SAMPLE}/Program.cs"

PINNED = (
    "using System.Globalization;\n"
    "CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;\n"
)


def lay_out(tmp_path, monkeypatch, sources, *, entry_point=PINNED, projects=None):
    """A repository holding only what the guard reads, with git kept out of it.

    One project by default; ``projects`` maps further project paths to the text of their
    entry point, each holding nothing else.
    """
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    layout = {SAMPLE: (sources, entry_point), **{
        project: ({}, entry) for project, entry in (projects or {}).items()}}
    written = {}
    for project, (files, entry_text) in layout.items():
        written[project] = []
        (tmp_path / project).mkdir(parents=True, exist_ok=True)
        (tmp_path / project / "App.csproj").write_text(
            "<Project><PropertyGroup><OutputType>Exe</OutputType></PropertyGroup></Project>",
            encoding="utf-8")
        for name, text in {**files, guard.ENTRY_POINT: entry_text}.items():
            path = tmp_path / project / name
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_text(text, encoding="utf-8")
            written[project].append(f"{project}/{name}")

    monkeypatch.setattr(guard, "sample_projects", lambda: sorted(written))
    monkeypatch.setattr(guard, "tracked_sample_sources", lambda project: written[project])
    return written


def test_a_pinned_tree_with_no_formatted_hole_passes(tmp_path, monkeypatch, capsys):
    lay_out(tmp_path, monkeypatch, {
        "Lot1.cs": 'Console.WriteLine($"  score = {Inv.F3(value)}");\n',
    })

    exit_code = guard.main([PROG])

    assert exit_code == 0
    assert "ok" in capsys.readouterr().out


def test_a_formatted_hole_is_a_finding_naming_its_line(tmp_path, monkeypatch, capsys):
    lay_out(tmp_path, monkeypatch, {
        "Lot1.cs": "\n" + 'Console.WriteLine($"  score = {value:F3}");\n',
    })

    exit_code = guard.main([PROG])
    captured = capsys.readouterr().out

    assert exit_code == 1
    assert "Lot1.cs:2" in captured
    assert "{value:F3}" in captured


def test_a_named_argument_inside_the_expression_does_not_end_the_hole(tmp_path, monkeypatch, capsys):
    # The colon in "normalize: false" is not the format separator, and a guard
    # that split on the first one would report the wrong text or miss the hole.
    lay_out(tmp_path, monkeypatch, {
        "Lot5.cs": 'W($"{Accuracy.Score(cm, normalize: false):F0}");\n',
    })

    exit_code = guard.main([PROG])

    assert exit_code == 1
    assert "{Accuracy.Score(cm, normalize: false):F0}" in capsys.readouterr().out


def test_an_aligned_hole_is_reported_and_said_to_be_aligned(tmp_path, monkeypatch, capsys):
    # None exist today. If one is ever written, rewriting it to Inv.F3(expr)
    # has to keep the alignment, so the finding says which kind it is.
    lay_out(tmp_path, monkeypatch, {"Lot1.cs": 'W($"{value,10:F3}");\n'})

    exit_code = guard.main([PROG])

    assert exit_code == 1
    assert "aligned interpolated hole" in capsys.readouterr().out


def test_a_hole_with_no_format_specifier_is_left_to_the_pinned_culture(tmp_path, monkeypatch, capsys):
    # {count} and {ratio} are one syntax and two risks, which Program.cs covers
    # and no scan can: reporting this would make every string a finding.
    lay_out(tmp_path, monkeypatch, {"Lot1.cs": 'W($"{count} items, {ratio}");\n'})

    exit_code = guard.main([PROG])

    assert exit_code == 0
    assert "ok" in capsys.readouterr().out


def test_an_unpinned_entry_point_is_a_finding_even_with_no_holes(tmp_path, monkeypatch, capsys):
    lay_out(tmp_path, monkeypatch,
            {"Lot1.cs": 'W($"{Inv.F3(value)}");\n'},
            entry_point="Console.WriteLine(\"hello\");\n")

    exit_code = guard.main([PROG])
    captured = capsys.readouterr().out

    assert exit_code == 1
    assert "DefaultThreadCurrentCulture" in captured


def test_the_pin_is_matched_on_the_assignment_not_on_its_comment(tmp_path, monkeypatch, capsys):
    # Rewording the comment above the assignment must not fail the build.
    lay_out(tmp_path, monkeypatch,
            {"Lot1.cs": "// nothing\n"},
            entry_point="// any words at all\n"
                        "CultureInfo.DefaultThreadCurrentCulture   =   CultureInfo.InvariantCulture;\n")

    assert guard.main([PROG]) == 0
    assert "ok" in capsys.readouterr().out


def test_a_second_sample_that_does_not_pin_is_a_finding_naming_it(tmp_path, monkeypatch, capsys):
    # Every project under samples/ prints, so each entry point owes the pin (#1881 added one).
    lay_out(tmp_path, monkeypatch, {"Lot1.cs": "// nothing\n"},
            projects={"samples/Lodestar.Net8Consumer": 'Console.WriteLine("hello");\n'})

    exit_code = guard.main([PROG])
    captured = capsys.readouterr().out

    assert exit_code == 1
    assert "samples/Lodestar.Net8Consumer/Program.cs" in captured
    assert ENTRY_POINT not in captured


def test_no_sample_project_is_bad_shape_rather_than_a_clean_tree(tmp_path, monkeypatch, capsys):
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    monkeypatch.setattr(guard, "sample_projects", lambda: [])

    assert guard.main([PROG]) == 2
    assert capsys.readouterr().err


def test_no_tracked_source_is_bad_shape_rather_than_a_clean_tree(tmp_path, monkeypatch, capsys):
    # An empty list means the scan looked at nothing, which must never read as ok.
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    monkeypatch.setattr(guard, "sample_projects", lambda: [SAMPLE])
    monkeypatch.setattr(guard, "tracked_sample_sources", lambda project: [])

    exit_code = guard.main([PROG])

    assert exit_code == 2
    assert capsys.readouterr().err


def test_a_missing_entry_point_is_bad_shape_rather_than_a_finding(tmp_path, monkeypatch, capsys):
    # Sources present so the empty-list branch above cannot be what returns 2.
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    source = tmp_path / SAMPLE / "Lot1.cs"
    source.parent.mkdir(parents=True, exist_ok=True)
    source.write_text("// nothing\n", encoding="utf-8")
    (tmp_path / SAMPLE / "App.csproj").write_text(
        "<Project><PropertyGroup><OutputType>Exe</OutputType></PropertyGroup></Project>",
        encoding="utf-8")
    monkeypatch.setattr(guard, "sample_projects", lambda: [SAMPLE])
    monkeypatch.setattr(guard, "tracked_sample_sources",
                        lambda project: [f"{SAMPLE}/Lot1.cs"])

    exit_code = guard.main([PROG])

    assert exit_code == 2
    assert "Program.cs" in capsys.readouterr().err


def test_an_unrecognised_argument_is_bad_usage_on_stderr(capsys):
    exit_code = guard.main([PROG, "--nonsense"])
    captured = capsys.readouterr()

    assert exit_code == 2
    assert not captured.out
    assert captured.err


def test_the_sources_come_from_git_rather_than_a_glob():
    # bin/ and obj/ hold copies of every sample source, and editing those would
    # turn the guard green while the files that ship still printed in fr-FR.
    listed = [path for project in guard.sample_projects()
              for path in guard.tracked_sample_sources(project)]

    assert listed, "the real repository should track sample sources"
    assert all(part not in ("bin", "obj", "Generated")
               for path in listed for part in path.split("/"))


def test_every_project_under_samples_is_found():
    # Discovered, not listed: the three consoles CI runs are among them, whatever a later or a
    # local untracked sample adds, and nothing nested deeper than samples/<project>/ is.
    found = guard.sample_projects()

    assert {"samples/Lodestar.DocSnippets", "samples/Lodestar.Net8Consumer",
            "samples/Lodestar.Sample"} <= set(found)
    assert all(len(project.split("/")) == 2 for project in found)


def test_a_hole_whose_expression_holds_braces_is_still_found(tmp_path, monkeypatch, capsys):
    # The shape a first sweep missed: an object initializer in an argument list
    # puts balanced braces inside the hole, which no single regex can span.
    lay_out(tmp_path, monkeypatch, {
        "Lot5.cs": 'W($"{RocAuc.MultiClass(t, p, new Options { Average = a }):F3}");\n',
    })

    exit_code = guard.main([PROG])

    assert exit_code == 1
    assert "new Options { Average = a }):F3}" in capsys.readouterr().out


def test_json_in_a_string_literal_is_not_mistaken_for_a_hole(tmp_path, monkeypatch, capsys):
    # The sample embeds vocabularies as JSON. ":10}" there is data, and a guard
    # that flagged it would report findings nobody can act on.
    lay_out(tmp_path, monkeypatch, {
        "Lot3.cs": 'Utf8("""{"a":0,"b":1,"ke":10}""");\n',
    })

    assert guard.main([PROG]) == 0
    assert "ok" in capsys.readouterr().out


def test_a_library_sample_owes_no_program_cs(tmp_path, monkeypatch, capsys):
    # Only a console app has an entry point to pin; a library sample is still scanned for holes.
    lay_out(tmp_path, monkeypatch, {"Lot1.cs": 'Console.WriteLine($"{Inv.F3(value)}");\n'})
    library = "samples/Lodestar.Library"
    (tmp_path / library).mkdir(parents=True)
    (tmp_path / library / "Library.csproj").write_text("<Project />", encoding="utf-8")
    (tmp_path / library / "Helper.cs").write_text('var s = $"{value:F3}";\n', encoding="utf-8")
    monkeypatch.setattr(guard, "sample_projects", lambda: [SAMPLE, library])
    monkeypatch.setattr(guard, "tracked_sample_sources", lambda project: (
        [f"{SAMPLE}/Lot1.cs", ENTRY_POINT] if project == SAMPLE else [f"{library}/Helper.cs"]))

    exit_code = guard.main([PROG])
    captured = capsys.readouterr()

    assert exit_code == 1
    assert "Helper.cs:1" in captured.out
    assert "Program.cs" not in captured.out + captured.err



def test_a_program_cs_owes_the_pin_whatever_the_csproj_says(tmp_path, monkeypatch, capsys):
    # OutputType set in an imported file, or spelled otherwise, left the text match blind.
    lay_out(tmp_path, monkeypatch, {}, entry_point="Console.WriteLine(1.5);\n")
    (tmp_path / SAMPLE / "App.csproj").write_text("<Project />", encoding="utf-8")

    exit_code = guard.main([PROG])

    assert exit_code == 1
    assert f"{ENTRY_POINT}: does not pin" in capsys.readouterr().out
