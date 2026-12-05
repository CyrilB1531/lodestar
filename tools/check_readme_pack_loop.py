#!/usr/bin/env python3
"""Refuse a README pack loop that cannot restore the sample it is followed by (#597).

README.md introduces a `for p in src/Lodestar...` loop as "A runnable version of the
above, consuming the packages exactly as you would", and follows it with a
`dotnet run --project samples/Lodestar.Sample`. samples/NuGet.config maps Lodestar.* to
the local ./artifacts feed, so a package the loop does not pack is a package the sample
cannot restore -- the command fails as written, and nothing noticed.

Measured on 2026-09-10: the loop packed nine of the fifteen the sample references, and
five of the six missing had been missing for whole lots. Six hard-coded pack lists exist
in this repository -- seven until #1028 removed the one in build-test-pack -- and every one
that something reads stayed current, where this one did not.

That is the same shape #586 fixed for benchmarks, and tools/check_bench_map.py is the
model: read both sides from their own file and compare, so the divergence fails on the
commit that introduces it rather than going quiet until someone follows the instructions.

The sample's own <PackageReference> list is the source of truth, not src/: a package that
exists and that the sample does not consume has no business in a loop whose stated purpose
is to make the sample runnable. Order is not compared -- the loop reads dependency-first
and that is a matter of presentation.

samples/Lodestar.Net8Consumer is held to src/ instead, and to all of it: it is the one
consumer of the packages' netstandard dependency groups, so a package it does not reference
is a package whose net8.0 and net9.0 resolution nothing judges (#1881). Its list is read from
its csproj and compared with the packages that declare a version under src/, and the
count its Program.cs expects deployed is held to the same number.

Usage:  python tools/check_readme_pack_loop.py
        python tools/check_readme_pack_loop.py --help

Exit:   0 clean, 1 findings printed, 2 bad usage
"""

from __future__ import annotations

import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
README = ROOT / "README.md"
SAMPLE = ROOT / "samples" / "Lodestar.Sample" / "Lodestar.Sample.csproj"
CONSUMER = ROOT / "samples" / "Lodestar.Net8Consumer" / "Lodestar.Net8Consumer.csproj"
CONSUMER_PROGRAM = CONSUMER.parent / "Program.cs"
SRC = ROOT / "src"
ENCODING = "utf-8"
# The finding for a file this guard reads and cannot find.
MISSING = ": missing"

# One flat run, not a repeated group: a nested quantifier over optional whitespace splits
# the same run many ways, which is exponential backtracking (python:S5852, measured at 10s).
LOOP = re.compile(r"for p in([^;]*);\s*do")
DEPLOYED_COUNT = re.compile(r'"Lodestar packages deployed",[^;]*"(\d+)"\)')
PACKAGE_REFERENCE = re.compile(r'<PackageReference\s+Include="(Lodestar\.[A-Za-z.]+)"')


def label(path: pathlib.Path) -> str:
    """A repository-relative path, so a finding is the same on every machine."""
    try:
        return path.relative_to(ROOT).as_posix()
    except ValueError:
        # A path outside the tree, which only the unit tests hand this. Reporting it
        # whole beats raising out of a function whose job is to format a message.
        return path.as_posix()


def sample_packages() -> set[str]:
    """Every Lodestar package the packaging sample declares a reference to."""
    return set(PACKAGE_REFERENCE.findall(SAMPLE.read_text(encoding=ENCODING)))


def src_packages() -> set[str]:
    """Every publishable package: a project under src/ that declares its own version."""
    return {path.parent.name for path in SRC.glob("Lodestar.*/Version.props")}


def consumer_findings() -> list[str]:
    """What the netstandard consumer misses of src/, or references that src/ no longer holds."""
    if not CONSUMER.exists():
        return [f"{label(CONSUMER)}{MISSING}"]
    referenced = set(PACKAGE_REFERENCE.findall(CONSUMER.read_text(encoding=ENCODING)))
    published = src_packages()
    result = []
    if missing := sorted(published - referenced):
        result.append(
            f"{label(CONSUMER)}: does not reference {', '.join(missing)}, so no net8.0 or "
            "net9.0 app judges that package's netstandard dependency group (#1881).")
    if extra := sorted(referenced - published):
        result.append(
            f"{label(CONSUMER)}: references {', '.join(extra)}, which src/ does not publish.")
    if not CONSUMER_PROGRAM.exists():
        result.append(f"{label(CONSUMER_PROGRAM)}{MISSING}")
        return result
    count = DEPLOYED_COUNT.search(CONSUMER_PROGRAM.read_text(encoding=ENCODING))
    if count is None or int(count.group(1)) != len(published):
        result.append(
            f"{label(CONSUMER_PROGRAM)}: expects {count.group(1) if count else 'no'} Lodestar "
            f"packages deployed, where src/ publishes {len(published)}.")
    return result


def loop_packages(text: str) -> set[str] | None:
    """The packages the README's loop packs, or None when there is no loop to read."""
    match = LOOP.search(text)
    if match is None:
        return None

    # Whitespace and the backslash continuations fall out of split(); anything that is
    # not a src/Lodestar.* path is not a package this loop packs.
    return {
        token.removeprefix("src/")
        for token in match.group(1).split()
        if token.startswith("src/Lodestar.")
    }


def findings() -> list[str]:
    # The consumer's findings first, so a missing README, sample or loop does not hide them.
    result = consumer_findings()
    for path in (README, SAMPLE):
        if not path.exists():
            return [*result, f"{label(path)}{MISSING}"]

    packed = loop_packages(README.read_text(encoding=ENCODING))
    if packed is None:
        return [*result,
                f"{label(README)}: no `for p in src/Lodestar...; do` loop to check. It is what "
                "makes the sample runnable, and a README that lost it cannot be vouched for."]

    needed = sample_packages()
    missing = sorted(needed - packed)
    extra = sorted(packed - needed)

    if missing:
        result.append(
            f"{label(README)}: the pack loop does not pack {', '.join(missing)}, which "
            f"{label(SAMPLE)} references. samples/NuGet.config maps Lodestar.* to "
            "./artifacts, so the sample cannot restore and the documented command fails."
        )
    if extra:
        result.append(
            f"{label(README)}: the pack loop packs {', '.join(extra)}, which "
            f"{label(SAMPLE)} does not reference. The loop exists to make that sample "
            "runnable, so a package it never consumes only slows the instructions down."
        )

    return result


def main() -> int:
    if len(sys.argv) > 1:
        if sys.argv[1] in ("--help", "-h"):
            print(__doc__)
            return 0
        print(__doc__)
        return 2

    found = findings()
    for finding in found:
        print(finding)
    if not found:
        print(f"ok  the README pack loop packs the {len(sample_packages())} packages "
              f"the sample references, and the net8 consumer references all {len(src_packages())}")
    return 1 if found else 0


if __name__ == "__main__":
    raise SystemExit(main())
