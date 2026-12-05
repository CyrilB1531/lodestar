"""check_version_floor.py's three rules, each on the shape that breaks it.

#1739 removed the guard when src/ reached its siblings by project; #1877 brought the
published floors back, and with them a missing pin, an orphan one, a floor above its
package and a floor nuget.org does not hold.
"""

from __future__ import annotations

import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

import check_version_floor as guard  # noqa: E402

TEXT = "Lodestar.Text"
FUZZY = "Lodestar.Fuzzy"
NET = "net10.0"


def _tree(monkeypatch, tmp_path, pins, declared="1.0.0", edges=None):
    """A src/ pinning ``pins`` and declaring ``declared`` for each, under ``edges``."""
    src = tmp_path / "src"
    src.mkdir()
    entries = "".join(f'<PackageVersion Include="{p}" Version="{v}" />' for p, v in pins.items())
    (src / "Directory.Packages.props").write_text(
        f"<Project><ItemGroup>{entries}</ItemGroup></Project>", encoding="utf-8")
    for package in pins:
        (src / package).mkdir()
        (src / package / "Version.props").write_text(
            f"<Project><PropertyGroup><LodestarXVersion>{declared}</LodestarXVersion>"
            "</PropertyGroup></Project>", encoding="utf-8")
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    monkeypatch.setattr(guard, "SRC", src)
    monkeypatch.setattr(guard, "PACKAGES_PROPS", src / "Directory.Packages.props")
    monkeypatch.setattr(guard.check_nuspec_dependencies, "EXPECTED",
                        edges if edges is not None else {FUZZY: {NET: {TEXT: "1.0.0"}}})


def test_the_shipped_floors_hold_offline():
    assert guard.failures(check_feed=False) == []


def test_an_edge_without_a_floor_is_reported(monkeypatch, tmp_path):
    _tree(monkeypatch, tmp_path, {})

    found = guard.failures(check_feed=False)

    assert len(found) == 1
    assert f"pins no floor for {TEXT}" in found[0] and FUZZY in found[0]


def test_a_floor_no_package_depends_on_is_reported(monkeypatch, tmp_path):
    _tree(monkeypatch, tmp_path, {TEXT: "1.0.0", "Lodestar.Metrics": "1.0.0"})

    found = guard.failures(check_feed=False)

    assert len(found) == 1
    assert "Lodestar.Metrics, which no package depends on" in found[0]


def test_a_floor_above_the_declared_version_is_reported(monkeypatch, tmp_path):
    _tree(monkeypatch, tmp_path, {TEXT: "1.1.0"}, declared="1.0.0")

    found = guard.failures(check_feed=False)

    assert len(found) == 1
    assert "floor 1.1.0 is above the declared version 1.0.0" in found[0]


def test_a_floor_off_the_feed_is_reported_only_with_check_feed(monkeypatch, tmp_path):
    _tree(monkeypatch, tmp_path, {TEXT: "1.0.0"})
    monkeypatch.setattr(guard, "published_versions", lambda package: {"0.9.0"})

    assert guard.failures(check_feed=False) == []
    found = guard.failures(check_feed=True)
    assert len(found) == 1
    assert "floor 1.0.0 is not on nuget.org (published: 0.9.0)" in found[0]


def test_a_package_never_published_is_reported(monkeypatch, tmp_path):
    _tree(monkeypatch, tmp_path, {TEXT: "1.0.0"})
    monkeypatch.setattr(guard, "published_versions", lambda package: None)

    found = guard.failures(check_feed=True)

    assert len(found) == 1
    assert "not on nuget.org at all" in found[0]


def test_a_prerelease_sorts_below_its_release():
    assert guard.ordering_key("1.0.0-rc.1") < guard.ordering_key("1.0.0")
    assert guard.ordering_key("0.10.0") > guard.ordering_key("0.9.0")


def test_a_pin_without_its_package_is_a_finding_not_an_exit(monkeypatch, tmp_path):
    _tree(monkeypatch, tmp_path, {TEXT: "1.0.0"})
    (tmp_path / "src" / "Directory.Packages.props").write_text(
        '<Project><ItemGroup><PackageVersion Include="Lodestar.Text" Version="1.0.0" />'
        '<PackageVersion Include="Lodestar.Txt" Version="1.0.0" /></ItemGroup></Project>',
        encoding="utf-8")

    found = guard.failures(check_feed=False)

    assert len(found) == 2
    assert "Lodestar.Txt, which no package depends on" in found[0]
    assert "src/Lodestar.Txt/Version.props does not declare" in found[1]


def test_a_floor_is_matched_against_the_feed_case_insensitively(monkeypatch, tmp_path):
    # The flat container lists versions lowercased; a floor written 1.1.0-RC.1 is the same release.
    _tree(monkeypatch, tmp_path, {TEXT: "1.1.0-RC.1"}, declared="1.1.0")
    monkeypatch.setattr(guard, "published_versions", lambda package: {"1.1.0-rc.1"})

    assert guard.failures(check_feed=True) == []


def test_an_unpinned_edge_leaves_the_nuspec_table_importable(monkeypatch, tmp_path):
    # An exit there would end this guard on import, before it could name the edge.
    src = tmp_path / "src"
    src.mkdir()
    (src / "Directory.Packages.props").write_text("<Project />", encoding="utf-8")
    monkeypatch.setattr(guard.check_nuspec_dependencies, "SRC", src)

    nuspec = guard.check_nuspec_dependencies
    assert nuspec.edge_floor(TEXT) == nuspec.UNPINNED


def test_a_feed_outage_is_a_finding_beside_the_offline_ones(monkeypatch, tmp_path):
    # An exit there dropped the offline findings and printed no ::error:: annotation.
    _tree(monkeypatch, tmp_path, {TEXT: "1.0.0", "Lodestar.Metrics": "1.0.0"})

    def unreachable(package):
        raise guard.FeedUnreachable(f"nuget.org answered 503 for {package}")

    monkeypatch.setattr(guard, "published_versions", unreachable)

    found = guard.failures(check_feed=True)

    assert any("Lodestar.Metrics, which no package depends on" in f for f in found)
    assert f"nuget.org answered 503 for {TEXT}" in found


def test_both_guards_read_a_pin_whatever_its_attribute_order(monkeypatch, tmp_path):
    # The nuspec check once matched Include before Version only, so the two guards disagreed.
    src = tmp_path / "src"
    src.mkdir()
    (src / "Directory.Packages.props").write_text(
        '<Project><ItemGroup><PackageVersion Version="1.0.0" Include="Lodestar.Text" />'
        "</ItemGroup></Project>", encoding="utf-8")
    monkeypatch.setattr(guard.check_nuspec_dependencies, "SRC", src)
    monkeypatch.setattr(guard, "PACKAGES_PROPS", src / "Directory.Packages.props")

    assert guard.check_nuspec_dependencies.edge_floor(TEXT) == "1.0.0"
    assert guard.floors() == {TEXT: "1.0.0"}
