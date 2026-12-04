"""Each package README's dependency list says what its packed nuspec declares.

The README is the page NuGet shows, and its floors had drifted a patch behind the sibling versions
pack emits (Lodestar.Text 0.7.0 where the nuspec said 0.7.1), with the netstandard2.0 polyfills
left out altogether (#1881). check_nuspec_dependencies.py's EXPECTED already states every
package's groups from Version.props, offline, so the lists are compared against it rather than
against a pack: each dependency once, its floor, and the frameworks it is limited to when it is
not in every group.
"""
import pathlib
import re
import sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1]))

import check_nuspec_dependencies as nuspec  # noqa: E402

ROOT = pathlib.Path(__file__).resolve().parents[2]
LABELS = {nuspec.NET: "net10.0", nuspec.NETSTANDARD: "netstandard2.0", nuspec.NETSTANDARD21: "netstandard2.1"}
BULLET = re.compile(r"^- `(?P<id>[^`]+)` (?P<floor>\d[\d.]*) or later(?P<limit>.*)$")


def stated(package: str) -> dict[str, str]:
    """The README's dependency bullets, as id -> the rest of the line after the floor."""
    text = (ROOT / "src" / package / "README.md").read_text(encoding="utf-8")
    section = text[text.index("## Dependencies"):text.index("## Documentation")]
    bullets = [line for line in section.splitlines() if line.startswith("- ")]
    if bullets == ["- none"]:
        return {}
    found = {}
    for line in bullets:
        match = BULLET.match(line)
        assert match, f"src/{package}/README.md: unreadable dependency line {line!r}"
        assert match["id"] not in found, f"src/{package}/README.md: lists {match['id']} twice"
        found[match["id"]] = f"{match['floor']}{match['limit']}"
    return found


def expected(package: str) -> dict[str, str]:
    """What EXPECTED says the same list must hold."""
    groups = nuspec.EXPECTED[package]
    frameworks: dict[str, dict[str, str]] = {}
    for framework, dependencies in groups.items():
        for dependency, floor in dependencies.items():
            frameworks.setdefault(dependency, {})[framework] = floor
    lines = {}
    for dependency, floors in frameworks.items():
        distinct = set(floors.values())
        # One README line states one floor; EXPECTED giving two would need a line per framework.
        assert len(distinct) == 1, f"{package}: {dependency} has a floor per framework, {floors}"
        (floor,) = distinct
        limit = "" if len(floors) == len(groups) else (
            ", on " + " and ".join(f"`{LABELS[f]}`" for f in floors) + " only")
        lines[dependency] = f"{floor}{limit}"
    return lines


def test_every_readme_lists_exactly_what_its_nuspec_declares():
    for package in nuspec.EXPECTED:
        listed, owed = stated(package), expected(package)
        assert listed == owed, (
            f"src/{package}/README.md lists {listed}, where EXPECTED declares {owed}")


def _readme(tmp_path, monkeypatch, bullets):
    readme = tmp_path / "src" / "Lodestar.Text" / "README.md"
    readme.parent.mkdir(parents=True)
    readme.write_text("## Dependencies\n\n" + "\n".join(bullets) + "\n\n## Documentation\n",
                      encoding="utf-8")
    monkeypatch.setattr(sys.modules[__name__], "ROOT", tmp_path)


def test_a_dependency_listed_twice_is_refused_naming_the_package(tmp_path, monkeypatch):
    _readme(tmp_path, monkeypatch, ["- `System.Memory` 4.6.3 or later",
                                    "- `System.Memory` 4.6.1 or later, on `netstandard2.0` only"])
    try:
        stated("Lodestar.Text")
    except AssertionError as refusal:
        assert "Lodestar.Text" in str(refusal) and "twice" in str(refusal)
    else:
        raise AssertionError("a duplicated dependency line was accepted")


def test_a_floor_per_framework_is_refused_naming_the_package(monkeypatch):
    monkeypatch.setitem(nuspec.EXPECTED, "Lodestar.Text", {
        nuspec.NET: {"Lodestar.Abstractions": "0.2.1"},
        nuspec.NETSTANDARD: {"Lodestar.Abstractions": "0.2.0"}})
    try:
        expected("Lodestar.Text")
    except AssertionError as refusal:
        assert "Lodestar.Text" in str(refusal) and "Lodestar.Abstractions" in str(refusal)
    else:
        raise AssertionError("two floors for one dependency were accepted")
