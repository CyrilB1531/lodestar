"""The guard's own tests, over the shapes that actually reached this repository.

Issue #529 exists because ``Lodestar.Text`` and ``Lodestar.Decomposition`` ran 832
tests against the net10.0 ``Lodestar.Abstractions`` while reporting green. Both
fixtures below are those two projects' real shapes -- the broken one as committed,
the fixed one as this branch leaves it -- rather than examples someone invented.
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

import check_netstandard_guards as guard  # noqa: E402

GUARD_FILE = "NetStandardAssemblyGuardTests.cs"

# Lodestar.Text's own dependency line, verbatim from src/Lodestar.Text/Lodestar.Text.csproj.
SRC_WITH_DEPENDENCY = """<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <PackageReference Include="Lodestar.Abstractions" />
  </ItemGroup>
</Project>
"""

SRC_STANDALONE = """<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <PackageReference Include="PolySharp" />
  </ItemGroup>
</Project>
"""

# The mirror as it stood before #529: its own library pinned, the dependency not.
MIRROR_UNPINNED = """<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="../../src/Lodestar.Text/Lodestar.Text.csproj"
                      SetTargetFramework="TargetFramework=netstandard2.0" />
  </ItemGroup>
</Project>
"""

MIRROR_PINNED = """<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="../../src/Lodestar.Text/Lodestar.Text.csproj"
                      SetTargetFramework="TargetFramework=netstandard2.0" />
    <ProjectReference Include="../../src/Lodestar.Abstractions/Lodestar.Abstractions.csproj"
                      SetTargetFramework="TargetFramework=netstandard2.0" />
  </ItemGroup>
</Project>
"""


def _tree(tmp_path, *, source: str, mirror: str, with_guard: bool) -> Path:
    """Builds a repository shaped the way the guard walks one, and points it there."""
    (tmp_path / "src" / "Lodestar.Text").mkdir(parents=True)
    (tmp_path / "src" / "Lodestar.Text" / "Lodestar.Text.csproj").write_text(source)

    mirror_dir = tmp_path / "tests" / "Lodestar.Text.NetStandard.Tests"
    mirror_dir.mkdir(parents=True)
    (mirror_dir / "Lodestar.Text.NetStandard.Tests.csproj").write_text(mirror)
    if with_guard:
        (mirror_dir / GUARD_FILE).write_text("// guard")

    guard.ROOT = tmp_path
    return mirror_dir


def test_a_pinned_mirror_with_a_guard_passes(tmp_path):
    _tree(tmp_path, source=SRC_WITH_DEPENDENCY, mirror=MIRROR_PINNED, with_guard=True)

    assert guard.main() == 0


def test_an_unpinned_dependency_is_reported(tmp_path):
    mirror = _tree(tmp_path, source=SRC_WITH_DEPENDENCY, mirror=MIRROR_UNPINNED, with_guard=True)

    failures = guard.failures_in(mirror)

    assert len(failures) == 1
    assert "Lodestar.Abstractions" in failures[0]
    assert "SetTargetFramework does not cross a PackageReference" in failures[0]


def test_a_missing_guard_file_is_reported(tmp_path):
    mirror = _tree(tmp_path, source=SRC_WITH_DEPENDENCY, mirror=MIRROR_PINNED, with_guard=False)

    failures = guard.failures_in(mirror)

    assert len(failures) == 1
    assert GUARD_FILE in failures[0]


def test_both_failures_are_reported_together(tmp_path):
    """Stopping at the first would hide the second behind a fix for it."""
    mirror = _tree(tmp_path, source=SRC_WITH_DEPENDENCY, mirror=MIRROR_UNPINNED, with_guard=False)

    assert len(guard.failures_in(mirror)) == 2


def test_a_library_with_no_lodestar_dependency_needs_no_pin(tmp_path):
    mirror = _tree(tmp_path, source=SRC_STANDALONE, mirror=MIRROR_UNPINNED, with_guard=True)

    assert guard.failures_in(mirror) == []


def test_the_real_repository_passes():
    """The check this branch exists to make true, run against the tree itself."""
    guard.ROOT = Path(__file__).resolve().parents[2]

    assert guard.main() == 0


def _library(tmp_path, package, targets, body=""):
    """A src/ csproj declaring a framework list, which the contract checks read."""
    path = tmp_path / "src" / package
    path.mkdir(parents=True, exist_ok=True)
    (path / f"{package}.csproj").write_text(
        f"<Project><PropertyGroup><TargetFrameworks>{targets}"
        f"</TargetFrameworks></PropertyGroup>{body}</Project>", encoding="utf-8")


def _mirror(tmp_path, package, pin):
    """A mirror carrying its guard file and one pinned project reference."""
    path = tmp_path / "tests" / f"{package}.NetStandard.Tests"
    path.mkdir(parents=True, exist_ok=True)
    (path / "NetStandardAssemblyGuardTests.cs").write_text("// guard", encoding="utf-8")
    (path / "mirror.csproj").write_text(
        f'<Project><ItemGroup><ProjectReference Include="../../src/{package}/{package}.csproj" '
        f'SetTargetFramework="TargetFramework={pin}" /></ItemGroup></Project>', encoding="utf-8")
    return path


def test_the_contract_is_read_per_package_not_from_a_constant(monkeypatch, tmp_path):
    """Lodestar.Gpu replays 2.1, because ILGPU ships no 2.0 asset (#444, decision 0003)."""
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    _library(tmp_path, "Lodestar.Gpu", "net10.0;netstandard2.1")
    mirror = _mirror(tmp_path, "Lodestar.Gpu", "netstandard2.1")

    assert guard.contract_of("Lodestar.Gpu") == "netstandard2.1"
    assert guard.failures_in(mirror) == []


def test_a_mirror_pinning_the_wrong_contract_is_reported(monkeypatch, tmp_path):
    """The finding that did not exist before: a 2.1 library mirrored as if it were 2.0.

    This passed vacuously under the old guard. Lodestar.Gpu has no Lodestar dependency
    to pin, so the loop over dependencies had nothing to iterate, nothing was reported,
    and the mirror's own assembly guard asserted a framework the assembly did not carry.
    """
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    _library(tmp_path, "Lodestar.Gpu", "net10.0;netstandard2.1")
    mirror = _mirror(tmp_path, "Lodestar.Gpu", "netstandard2.0")

    failures = guard.failures_in(mirror)

    assert len(failures) == 1
    assert "pins nothing to netstandard2.1" in failures[0]


def test_a_library_that_does_not_ship_its_mirror_contract_is_reported(monkeypatch, tmp_path):
    """The other direction: the table says 2.1 and the library never declares it."""
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    _library(tmp_path, "Lodestar.Gpu", "net10.0")
    mirror = _mirror(tmp_path, "Lodestar.Gpu", "netstandard2.1")

    failures = guard.failures_in(mirror)

    assert len(failures) == 1
    assert "MIRRORED" in failures[0]


def test_a_default_package_still_replays_netstandard2_0(monkeypatch, tmp_path):
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    _library(tmp_path, "Lodestar.Text", "net10.0;netstandard2.0")
    mirror = _mirror(tmp_path, "Lodestar.Text", "netstandard2.0")

    assert guard.contract_of("Lodestar.Text") == "netstandard2.0"
    assert guard.failures_in(mirror) == []


def _reference(dependency, by_project):
    """A src/ edge, by package as src/ declares it (#1877), or by project as #1739 had it."""
    if by_project:
        return (f'<ItemGroup><ProjectReference Include="../{dependency}/{dependency}.csproj" />'
                '</ItemGroup>')
    return f'<ItemGroup><PackageReference Include="{dependency}" /></ItemGroup>'


def _chain(tmp_path, *, pins, by_project=False):
    """Lodestar.Fuzzy on Lodestar.Text on Lodestar.Abstractions, as src/ declares them (#888):
    every edge by package, or Fuzzy's by project and Text's by package, the mixed state #1877's
    first wave left."""
    for package, dependency in (("Lodestar.Fuzzy", "Lodestar.Text"),
                                ("Lodestar.Text", "Lodestar.Abstractions"),
                                ("Lodestar.Abstractions", None)):
        reference = (_reference(dependency, by_project and package == "Lodestar.Fuzzy")
                     if dependency else "")
        _library(tmp_path, package, "net10.0;netstandard2.0", reference)

    path = tmp_path / "tests" / "Lodestar.Fuzzy.NetStandard.Tests"
    path.mkdir(parents=True)
    (path / GUARD_FILE).write_text("// guard", encoding="utf-8")
    references = "".join(
        f'<ProjectReference Include="../../src/{pin}/{pin}.csproj" '
        f'SetTargetFramework="TargetFramework=netstandard2.0" />' for pin in pins)
    (path / "mirror.csproj").write_text(
        f"<Project><ItemGroup>{references}</ItemGroup></Project>", encoding="utf-8")
    return path


def test_a_dependency_reached_through_another_package_is_reported(monkeypatch, tmp_path):
    """The shape #888 found: the direct dependency pinned, the one beneath it not."""
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    mirror = _chain(tmp_path, pins=["Lodestar.Fuzzy", "Lodestar.Text"])

    failures = guard.failures_in(mirror)

    assert len(failures) == 1
    assert "Lodestar.Abstractions" in failures[0]
    assert "through another package" in failures[0]


def test_a_dependency_reached_by_project_is_followed_too(monkeypatch, tmp_path):
    """Before #1877 the guard read PackageReference alone, so every edge #1739 turned into a
    ProjectReference left it nothing to check; the Lodestar.Fuzzy mirror without its
    Lodestar.Text pin loaded that assembly's net10.0 build, measured on 2026-12-04."""
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    mirror = _chain(tmp_path, pins=["Lodestar.Fuzzy", "Lodestar.Abstractions"], by_project=True)

    failures = guard.failures_in(mirror)

    assert len(failures) == 1
    assert "depends on Lodestar.Text" in failures[0]
    assert guard.dependencies_of("Lodestar.Fuzzy") == {"Lodestar.Text", "Lodestar.Abstractions"}


def test_a_mirror_pinning_the_whole_chain_passes(monkeypatch, tmp_path):
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    mirror = _chain(tmp_path, pins=["Lodestar.Fuzzy", "Lodestar.Text", "Lodestar.Abstractions"])

    assert guard.failures_in(mirror) == []


def test_the_dependencies_are_followed_to_the_end_of_the_chain(monkeypatch, tmp_path):
    monkeypatch.setattr(guard, "ROOT", tmp_path)
    _chain(tmp_path, pins=[])

    assert guard.dependencies_of("Lodestar.Fuzzy") == {"Lodestar.Text", "Lodestar.Abstractions"}
    assert guard.dependencies_of("Lodestar.Abstractions") == set()


def _gpu_on_abstractions(tmp_path, abstractions_pin):
    """A 2.1 Lodestar.Gpu depending on a Lodestar.Abstractions that ships no 2.1 build."""
    _library(tmp_path, "Lodestar.Gpu", "net10.0;netstandard2.1",
             '<ItemGroup><PackageReference Include="Lodestar.Abstractions" /></ItemGroup>')
    _library(tmp_path, "Lodestar.Abstractions", "net10.0;netstandard2.0")
    mirror = _mirror(tmp_path, "Lodestar.Gpu", "netstandard2.1")
    csproj = mirror / "mirror.csproj"
    csproj.write_text(csproj.read_text(encoding="utf-8").replace(
        "</ItemGroup>",
        '<ProjectReference Include="../../src/Lodestar.Abstractions/Lodestar.Abstractions.csproj" '
        f'SetTargetFramework="TargetFramework={abstractions_pin}" /></ItemGroup>'), encoding="utf-8")
    return mirror


def test_a_2_1_mirror_pins_a_dependency_without_2_1_to_netstandard2_0(monkeypatch, tmp_path):
    """Lodestar.Gpu reaches Lodestar.Abstractions by PackageReference since #1142, which has
    no netstandard2.1 build: the only pin that loads is its netstandard2.0 one."""
    monkeypatch.setattr(guard, "ROOT", tmp_path)

    assert guard.failures_in(_gpu_on_abstractions(tmp_path, "netstandard2.0")) == []


def test_a_2_1_mirror_pinning_such_a_dependency_to_2_1_is_reported(monkeypatch, tmp_path):
    monkeypatch.setattr(guard, "ROOT", tmp_path)

    failures = guard.failures_in(_gpu_on_abstractions(tmp_path, "netstandard2.1"))

    assert len(failures) == 1
    assert 'SetTargetFramework="TargetFramework=netstandard2.0"' in failures[0]
