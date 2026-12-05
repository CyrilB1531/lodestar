#!/usr/bin/env python3
"""Fail when a sample can print a number in the contributor's culture.

Every console app under samples/ is one CI runs, and a contributor reads its
output to see that a package works. Lodestar.Sample, the packaging gate, is
where this was found. String interpolation
formats through CurrentCulture, so `{value:F3}` printed 0,807 on a French
console and 0.807 on CI -- the same commit, two outputs, and nothing failing,
because the gate checks that every public type is reachable rather than what
the run said (#205).

CA1305 cannot catch this. It fires on an explicit ToString(string) and never on
an interpolated hole, at any AnalysisMode -- the gap is in the rule, not in the
configuration, so raising AnalysisLevel would not surface one of them.

Two things are checked, because neither covers the other:

  1. No interpolated hole carries a numeric format specifier. Those are the
     rewritable ones, and Inv.F3(...) is what they become.
  2. Each console app's Program.cs still pins the thread culture. That covers what a syntactic
     scan cannot -- a bare {value} hole whose expression is a double, which
     reads exactly like a bare {count} hole whose expression is an int.

Exit codes: 0 clean, 1 a finding, 2 bad usage or a tree that is not shaped as
expected.
"""
from __future__ import annotations

import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SAMPLES = "samples"
ENTRY_POINT = "Program.cs"
HELPER = "samples/Lodestar.Sample/Inv.cs"

# A hole's closing half, walked backwards to its brace by _opening_brace below.
# Letter then digits only -- the sample embeds JSON, where ":10}" is data.
FORMAT_SUFFIX = re.compile(r":[A-Za-z]\d*\}")

# {expr,10:F3}. Reported like the rest, and named, because the rewrite to
# Inv.F3(expr) has to keep the alignment rather than swallow it.
ALIGNED_HOLE = re.compile(r"^\{.*,\s*-?\d+\s*:[A-Za-z]\d*\}$")

# What makes a project a console app, and so one owing a Program.cs that pins the culture.
EXECUTABLE = re.compile(r"<OutputType>\s*Exe\s*</OutputType>", re.IGNORECASE)

# What Program.cs must still do. Matched on the assignment rather than on the
# comment above it, so rewording the comment does not fail the build.
PINS_CULTURE = re.compile(
    r"CultureInfo\.DefaultThreadCurrentCulture\s*=\s*CultureInfo\.InvariantCulture")

USAGE = "usage: check_sample_culture.py"
ENCODING = "utf-8"


def sample_projects() -> list[str]:
    """Every project directly under samples/, repository-relative, found by its .csproj.

    Discovered rather than listed, so a sample added later is checked without anyone
    remembering this file; a committed and an uncommitted one count alike, as the
    sources below do, while an ignored one does not.
    """
    listed = subprocess.run(
        ["git", "-C", str(ROOT), "ls-files",
         "--cached", "--others", "--exclude-standard", f"{SAMPLES}/*/*.csproj"],
        capture_output=True, text=True, check=True)
    return sorted({str(Path(p).parent.as_posix()) for p in listed.stdout.split()
                   if len(Path(p).parts) == 3 and (ROOT / p).is_file()})


def is_executable(project: str) -> bool:
    """Whether a sample owes a pinned Program.cs: it has one, or its .csproj says it is a console app.

    The Program.cs alone suffices, because OutputType can come from an imported file or a
    differently spelled element the text match would not see.
    """
    return (ROOT / project / ENTRY_POINT).exists() or any(
        EXECUTABLE.search(csproj.read_text(encoding=ENCODING))
        for csproj in (ROOT / project).glob("*.csproj"))


def tracked_sample_sources(project: str) -> list[str]:
    """One sample's .cs files, committed or not, repository-relative, never bin/ or obj/.

    git ls-files rather than a glob: the build output holds copies of these same
    sources, and a sweep that reached them would report findings nobody can fix
    while a green run proved nothing about the files that ship.
    """
    listed = subprocess.run(
        ["git", "-C", str(ROOT), "ls-files",
         "--cached", "--others", "--exclude-standard", f"{project}/*.cs"],
        capture_output=True, text=True, check=True)

    # `--others` reaches a sample not yet committed; `--exclude-standard` keeps the build
    # output this docstring rules out, and DocSnippets' generated sources, from coming back in.
    return [p for p in listed.stdout.split() if (ROOT / p).is_file()]


def _opening_brace(line: str, close: int) -> int:
    """The index of the brace that opens the hole closing at <paramref>close</paramref>, or -1.

    Walked backwards with a depth counter rather than matched: the expression can
    hold balanced braces of its own, and an object initializer in an argument list
    routinely does.
    """
    depth = 0
    for index in range(close, -1, -1):
        if line[index] == "}":
            depth += 1
        elif line[index] == "{":
            depth -= 1
            if depth == 0:
                return index
    return -1


def formatted_holes(line: str) -> list[str]:
    """Every interpolated hole on one line that carries a format specifier."""
    holes = []
    for suffix in FORMAT_SUFFIX.finditer(line):
        close = suffix.end() - 1
        start = _opening_brace(line, close)
        if start >= 0:
            holes.append(line[start:close + 1])
    return holes


def _holes_in(relative: str) -> list[str]:
    """Every formatted hole in one file, already rendered as a finding line."""
    findings = []
    text = (ROOT / relative).read_text(encoding=ENCODING)
    for number, line in enumerate(text.splitlines(), start=1):
        for hole in formatted_holes(line):
            kind = "aligned " if ALIGNED_HOLE.match(hole) else ""
            findings.append(
                f"{relative}:{number}: {kind}interpolated hole formats with the "
                f"current culture: {hole}")
    return findings


def _entry_point_pin(project: str) -> list[str] | None:
    """The finding for an executable whose entry point leaves the culture unpinned.

    None when the entry point is missing, which main turns into exit code 2.
    """
    entry_point = f"{project}/{ENTRY_POINT}"
    entry = ROOT / entry_point
    if not entry.exists():
        print(f"error: {entry_point} is missing", file=sys.stderr)
        return None
    if PINS_CULTURE.search(entry.read_text(encoding=ENCODING)):
        return []
    return [f"{entry_point}: does not pin CultureInfo.DefaultThreadCurrentCulture "
            "to InvariantCulture, which is what covers a hole carrying no format "
            "specifier"]


def main(argv: list[str]) -> int:
    if argv[1:]:
        print(USAGE, file=sys.stderr)
        return 2

    projects = sample_projects()
    if not projects:
        print(f"error: no project under {SAMPLES}/", file=sys.stderr)
        return 2

    findings = []
    scanned = 0
    for project in projects:
        sources = tracked_sample_sources(project)
        if not sources:
            print(f"error: no .cs files under {project}", file=sys.stderr)
            return 2
        scanned += len(sources)
        for relative in sources:
            findings.extend(_holes_in(relative))

        if is_executable(project):
            pin = _entry_point_pin(project)
            if pin is None:
                return 2
            findings.extend(pin)

    if findings:
        for finding in findings:
            print(finding)
        print(f"\n{len(findings)} finding(s). Print numbers through an invariant formatter, "
              f"as Inv.F3 and its siblings in {HELPER} do; see issue #205.")
        return 1

    print(f"ok  {scanned} sources in {len(projects)} samples print no number in the "
          "contributor's culture")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
