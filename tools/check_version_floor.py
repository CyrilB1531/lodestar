#!/usr/bin/env python3
"""Assert the published floors behind each inter-package edge still hold.

Every ``src/`` package reaches its ``Lodestar.*`` siblings by ``PackageReference``, at a
floor ``src/Directory.Packages.props`` pins (#1877), and nothing in the build objects when
that floor drifts from what the repository declares or what nuget.org holds. Three rules:

1. **One floor per edge, and no other.** The siblings pinned there are exactly the ones
   ``tools/check_nuspec_dependencies.py``'s ``EXPECTED`` names as a dependency. A missing
   pin fails restore, but an orphan one stays silent and reads as an edge nobody has.
2. **The floor must not exceed the declared version** in ``src/<package>/Version.props``.
   A floor above it asks consumers for a version this repository has not written yet.
3. **The floor must already be on nuget.org.** It is what makes ``git clone && dotnet
   build`` work with no pack step, so a floor naming an unpublished version breaks a clean
   clone -- on a contributor's machine, not on the one that raised it, whose cache still
   has the package.

Rule 3 needs the network, so it is opt-in via ``--check-feed``; CI passes it. Before
#1877 this read three hand-kept copies of each floor (#1739 removed it whole); the
``.nuspec`` check now reads the pin itself, so the copies it compared are one.

Usage:  python tools/check_version_floor.py [--check-feed]
"""

from __future__ import annotations

import json
import pathlib
import re
import sys
import time
import urllib.error
import urllib.request

import check_nuspec_dependencies

ROOT = pathlib.Path(__file__).resolve().parent.parent
SRC = ROOT / "src"
PACKAGES_PROPS = SRC / "Directory.Packages.props"

FLAT_CONTAINER = "https://api.nuget.org/v3-flatcontainer/{id}/index.json"
SIBLING = "Lodestar."
ATTEMPTS = 3
RETRY_SECONDS = 10
DECLARED = re.compile(r"<Lodestar\w*Version>([^<]+)</Lodestar\w*Version>")


def edges() -> dict[str, set[str]]:
    """Each sibling some package depends on, with the packages that depend on it."""
    found: dict[str, set[str]] = {}
    for package, groups in check_nuspec_dependencies.EXPECTED.items():
        for dependencies in groups.values():
            for dependency in dependencies:
                if dependency.startswith(SIBLING):
                    found.setdefault(dependency, set()).add(package)
    return found


def floors() -> dict[str, str]:
    """Every Lodestar.* floor src/Directory.Packages.props pins."""
    return {package: version for package, version
            in check_nuspec_dependencies.pinned_versions(PACKAGES_PROPS).items()
            if package.startswith(SIBLING)}


def declared_version(package: str) -> str | None:
    """The version the package gives itself, or None when src/ declares none."""
    props = SRC / package / "Version.props"
    match = DECLARED.search(props.read_text(encoding="utf-8")) if props.exists() else None
    return match.group(1).strip() if match else None


def ordering_key(version: str) -> tuple[tuple[int, ...], int]:
    """Order releases numerically, and sort a prerelease below its release.

    Enough for the comparison this script makes -- it is not a full SemVer
    implementation, and does not order two prereleases of the same version
    against each other.
    """
    release, _, prerelease = version.partition("-")
    numbers = tuple(int(part) for part in release.split(".") if part.isdigit())
    return numbers, 0 if prerelease else 1


class FeedUnreachable(Exception):
    """nuget.org did not answer for one package; a finding, so the other rules still report."""


def published_versions(package: str) -> set[str] | None:
    """Every version of the package on nuget.org, lowercased as the feed lists them, or None if
    it has never shipped. Three attempts, since a required check should not fail on one stall."""
    url = FLAT_CONTAINER.format(id=package.lower())
    for attempt in range(1, ATTEMPTS + 1):
        try:
            with urllib.request.urlopen(url, timeout=30) as response:
                return {version.lower() for version in json.load(response)["versions"]}
        except urllib.error.HTTPError as error:
            if error.code == 404:
                return None
            failure = f"nuget.org answered {error.code} for {package}"
        except (OSError, ValueError, KeyError) as error:
            # URLError and a read timeout are both OSError; a truncated body is a ValueError.
            failure = f"could not read {package} from nuget.org: {error}"
        if attempt < ATTEMPTS:
            time.sleep(RETRY_SECONDS)
    raise FeedUnreachable(failure)


def failures(check_feed: bool) -> list[str]:
    """Every rule, on every floor, before anything is reported."""
    graph, pinned = edges(), floors()
    props = PACKAGES_PROPS.relative_to(ROOT)
    found = [f"{props} pins no floor for {package}, which {' and '.join(sorted(graph[package]))} "
             f"depend on" for package in sorted(graph.keys() - pinned.keys())]
    found += [f"{props} pins {package}, which no package depends on: an orphan floor reads as an "
              f"edge check_nuspec_dependencies.py does not have"
              for package in sorted(pinned.keys() - graph.keys())]

    for package, floor in sorted(pinned.items()):
        declared = declared_version(package)
        if declared is None:
            found.append(f"{props} pins {package}, which src/{package}/Version.props does not "
                         f"declare a version for")
            continue
        if ordering_key(floor) > ordering_key(declared):
            found.append(f"the {package} floor {floor} is above the declared version {declared}: "
                         f"its dependents would require a {package} this repository has not "
                         f"written")
        if check_feed:
            try:
                published = published_versions(package)
            except FeedUnreachable as outage:
                found.append(str(outage))
                continue
            if published is None:
                found.append(f"{package} is not on nuget.org at all, so the floor {floor} "
                             f"cannot resolve for a clean clone")
            elif floor.lower() not in published:
                found.append(f"the {package} floor {floor} is not on nuget.org (published: "
                             f"{', '.join(sorted(published, key=ordering_key))}), so a clean "
                             f"clone cannot restore its dependents")
    return found


def main(argv: list[str]) -> int:
    check_feed = False
    for argument in argv[1:]:
        if argument == "--check-feed":
            check_feed = True
        else:
            print(__doc__, file=sys.stderr)
            return 2

    found = failures(check_feed)
    for failure in found:
        print(f"::error::{failure}")
    if found:
        return 1

    graph = edges()
    for package, floor in sorted(floors().items()):
        print(f"ok  {package} declares {declared_version(package)}, "
              f"{', '.join(sorted(graph[package]))} floor it at {floor}"
              + (", published" if check_feed else ""))
    return 0


if __name__ == "__main__":
    raise SystemExit(main(sys.argv))
