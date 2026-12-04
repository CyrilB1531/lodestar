#!/usr/bin/env python3
"""Assert every netstandard2.0 mirror really mirrors, and says so.

Each ``tests/<Package>.NetStandard.Tests`` project links its sibling suite's sources
and pins the library under test to the netstandard2.0 build with
``SetTargetFramework``. That pin is the whole point of the project: without it the
assemblies shipped to .NET Framework, Mono and Unity are compile-verified but never
executed.

Two things make the pin fail silently, and this checks both.

1. **``SetTargetFramework`` does not travel across a ``PackageReference``**, nor down to a
   transitive ``ProjectReference``. ``src/`` reaches a published sibling by package and any
   other by project (#1877), NuGet resolves package assets against the *consuming* project's
   framework — net10.0 for a mirror — and a transitive project negotiates against it too:
   measured on 2026-12-04, the ``Lodestar.Fuzzy`` mirror without its ``Lodestar.Text`` pin
   loaded ``.NETCoreApp,Version=v10.0``. So a mirror that pins only its own library still
   loads its dependencies' net10.0 build.
   Every ``Lodestar.*`` package a library depends on, **directly or through another
   one**, therefore needs its own pinned ``ProjectReference`` in the mirror. Measured on
   2026-09-02: ``Lodestar.Text`` and ``Lodestar.Decomposition`` were running against the
   net10.0 ``Lodestar.Abstractions``, 832 tests green and half of each one proving nothing
   (#529). Read on direct edges only, the same leak survived one hop further down in the
   ``Lodestar.Fuzzy``, ``Lodestar.Extensions.VectorData`` and ``Lodestar.Stats.TimeSeries``
   mirrors, which pinned ``Lodestar.Text`` or ``Lodestar.Decomposition`` and not the
   ``Lodestar.Abstractions`` beneath them (#888).

2. **Nothing asserts the pin at run time** unless the mirror carries
   ``NetStandardAssemblyGuardTests.cs``, which reads the loaded assembly's
   ``TargetFrameworkAttribute``. Three of seven mirrors had no such file, which is how
   rule 1's breakage survived.

Usage:  python tools/check_netstandard_guards.py
"""

from __future__ import annotations

import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent

GUARD = "NetStandardAssemblyGuardTests.cs"

# Every csproj is read as the SDK writes it.
ENCODING = "utf-8"

# The suffix every mirror's directory carries, spelled once.
SUFFIX = ".NetStandard.Tests"

# A library's dependencies, as the src project declares them: by package once the sibling is on
# nuget.org, by project until then (#1739, #1877).
SRC_SIBLING_REFERENCE = re.compile(
    r'<(?:PackageReference\s+Include="|ProjectReference\s+Include="[^"]*/)'
    r'(Lodestar\.[A-Za-z.]+?)(?:\.csproj)?"')

# long-comment: why the contract is a table rather than a constant. Every package
# targets netstandard2.0 except Lodestar.Gpu, whose dependency publishes no such asset
# and does publish a 2.1 one (decision 0003). Read against a constant, a 2.1 mirror
# passed this guard vacuously: before #1142 gave it Lodestar.Abstractions to pin, the loop
# below had nothing to iterate and nothing to report, while the guard printed "16
# netstandard2.0 mirrors" and one of them was not.
MIRRORED = {"Lodestar.Gpu": "netstandard2.1"}
DEFAULT_CONTRACT = "netstandard2.0"

SRC_TARGETS = re.compile(r"<TargetFrameworks?>([^<]+)</TargetFrameworks?>")


def contract_of(package: str) -> str:
    """The netstandard moniker this package's mirror has to pin."""
    return MIRRORED.get(package, DEFAULT_CONTRACT)


def source_project(package: str) -> pathlib.Path:
    """The src/ project a package is built from."""
    return ROOT / "src" / package / f"{package}.csproj"


def pin_contract(dependency: str, contract: str) -> str:
    """The moniker a mirror pins <paramref name="dependency"/> to: the mirror's own when the
    dependency declares it, netstandard2.0 otherwise -- Lodestar.Abstractions has no 2.1 build
    for the Lodestar.Gpu mirror to load."""
    project = source_project(dependency)
    if not project.is_file():
        return contract
    declared = {target.strip() for group in SRC_TARGETS.findall(project.read_text(encoding=ENCODING))
                for target in group.split(";")}
    return contract if contract in declared else DEFAULT_CONTRACT


def mirror_pins(text: str, contract: str) -> set[str]:
    """The Lodestar projects a mirror pins to <paramref name="contract"/>."""
    pattern = re.compile(
        r'<ProjectReference\s+Include="[^"]*/(Lodestar\.[A-Za-z.]+)\.csproj"'
        rf'\s+SetTargetFramework="TargetFramework={re.escape(contract)}"')
    return set(pattern.findall(text))


def dependencies_of(package: str) -> set[str]:
    """Every Lodestar package this one loads, directly or through another, read from src/."""
    found: set[str] = set()
    pending = [package]
    while pending:
        current = pending.pop()
        project = source_project(current)
        if not project.is_file():
            continue
        for dependency in SRC_SIBLING_REFERENCE.findall(project.read_text(encoding=ENCODING)):
            if dependency != package and dependency not in found:
                found.add(dependency)
                pending.append(dependency)
    return found


def mirrors() -> list[pathlib.Path]:
    return sorted((ROOT / "tests").glob(f"*{SUFFIX}"))


def failures_in(mirror: pathlib.Path) -> list[str]:
    package = mirror.name[: -len(SUFFIX)]
    found = []

    if not (mirror / GUARD).is_file():
        found.append(
            f"{mirror.relative_to(ROOT)}: no {GUARD}. Nothing asserts this suite loads the "
            f"netstandard2.0 assembly, so a reference that resolved back to net10.0 would "
            f"leave every test passing while proving nothing.")

    project = next(mirror.glob("*.csproj"), None)
    if project is None:
        found.append(f"{mirror.relative_to(ROOT)}: no .csproj.")
        return found

    source = source_project(package)
    if not source.is_file():
        found.append(f"{mirror.relative_to(ROOT)}: no library at src/{package}.")
        return found

    contract = contract_of(package)
    body = project.read_text(encoding=ENCODING)
    library = source.read_text(encoding=ENCODING)

    # long-comment: the library has to declare the contract its mirror claims to replay,
    # or a mirror pinning a framework that does not exist reads as a pass with an
    # unexecuted assembly behind it. A csproj declaring no framework at all is left
    # alone: it does not build, so the compiler reports it long before this does, and
    # the fixtures in tools/tests deliberately do not model one.
    declared = {target.strip() for group in SRC_TARGETS.findall(library)
                for target in group.split(";")}
    if declared and contract not in declared:
        found.append(
            f"src/{package}/{package}.csproj: targets {sorted(declared)} and its mirror "
            f"replays {contract}. One of the two is wrong, and tools/"
            f"check_netstandard_guards.py's MIRRORED is where the intended one is written.")
        return found

    if declared and not mirror_pins(body, contract) and (
            package in MIRRORED or SRC_SIBLING_REFERENCE.search(library)):
        found.append(
            f"{project.relative_to(ROOT)}: pins nothing to {contract}, so this suite replays "
            f"the net10.0 build of {package} and its guard asserts a framework the assembly "
            f"does not carry.")

    direct = set(SRC_SIBLING_REFERENCE.findall(library))
    for dependency in sorted(dependencies_of(package)):
        framework = pin_contract(dependency, contract)
        if dependency not in mirror_pins(body, framework):
            how = "depends on" if dependency in direct else "loads, through another package,"
            found.append(
                f"{project.relative_to(ROOT)}: {package} {how} {dependency}, which is not "
                f"pinned here. SetTargetFramework does not cross a PackageReference, nor reach a "
                f"transitive ProjectReference, so this suite loads {dependency}'s net10.0 build. "
                f"Add a ProjectReference to "
                f"../../src/{dependency}/{dependency}.csproj with "
                f"SetTargetFramework=\"TargetFramework={framework}\".")
    return found


def main() -> int:
    projects = mirrors()
    if not projects:
        print("::error::no tests/*.NetStandard.Tests projects found")
        return 1

    # Every mirror is checked before anything is reported: stopping at the first
    # failure would hide a second one behind a fix for the first.
    found = [failure for mirror in projects for failure in failures_in(mirror)]

    for failure in found:
        print(f"::error::{failure}")
    if found:
        return 1

    contracts = ", ".join(
        f"{mirror.name[: -len(SUFFIX)]} on {contract_of(mirror.name[: -len(SUFFIX)])}"
        for mirror in projects if mirror.name[: -len(".NetStandard.Tests")] in MIRRORED)
    print(f"ok  {len(projects)} netstandard mirrors carry a guard and pin every Lodestar "
          f"dependency they load ({contracts or 'all on ' + DEFAULT_CONTRACT})")
    return 0


if __name__ == "__main__":
    sys.exit(main())
