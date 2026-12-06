"""The nightly's permissions are keys GitHub accepts, and the publish runs no branch code.

Issue #464 was first fixed by asking for `workflows: write`. There is no such
permission scope: GitHub refused the whole file with "Unexpected value 'workflows'",
which takes a workflow out of service rather than failing one job. The publish job's own
comment in `.github/workflows/bench-nightly.yml` has the rest. The first test below is what would have caught it before the merge.
"""

from __future__ import annotations

import pathlib
import re
import sys

import pytest
import yaml

WORKFLOWS = pathlib.Path(__file__).resolve().parents[2] / ".github" / "workflows"
NIGHTLY = WORKFLOWS / "bench-nightly.yml"

# GitHub's `permissions:` scopes. A key outside this set is not a narrower grant --
# it is a parse error that disables the workflow entirely.
SCOPES = frozenset(
    {
        "actions",
        "attestations",
        "checks",
        "contents",
        "deployments",
        "discussions",
        "id-token",
        "issues",
        "models",
        "packages",
        "pages",
        "pull-requests",
        "repository-projects",
        "security-events",
        "statuses",
    }
)

# What "runs repository code" looks like in a `run:` block. `git` and `gh` are the
# runner's own binaries and are what the publish is allowed to call.
REPOSITORY_CODE = re.compile(r"(?<![\w/-])(python3?|dotnet|pip|npx|node)\s", re.MULTILINE)

PINNED = re.compile(r"^[\w.-]+/[\w.-]+(/[\w.-]+)*@[0-9a-f]{40}$")


def _blocks(workflow):
    """Every permissions block in the file, workflow-level and per job."""
    blocks = []
    if isinstance(workflow.get("permissions"), dict):
        blocks.append(("<workflow>", workflow["permissions"]))
    for name, job in workflow["jobs"].items():
        if isinstance(job.get("permissions"), dict):
            blocks.append((name, job["permissions"]))
    return blocks


@pytest.fixture(scope="module")
def workflow():
    return yaml.safe_load(NIGHTLY.read_text(encoding="utf-8"))


@pytest.mark.parametrize("path", sorted(WORKFLOWS.glob("*.yml")), ids=lambda p: p.name)
def test_every_permission_key_is_a_scope_github_knows(path):
    parsed = yaml.safe_load(path.read_text(encoding="utf-8"))
    for where, block in _blocks(parsed):
        unknown = sorted(set(block) - SCOPES)
        assert not unknown, f"{path.name}: {where} asks for {unknown}, which GitHub refuses"


def test_the_publish_job_runs_no_repository_code(workflow):
    for step in workflow["jobs"]["publish"]["steps"]:
        script = step.get("run")
        if script is None:
            continue
        found = REPOSITORY_CODE.search(script)
        assert found is None, f"publish: step calls {found.group(1)!r}"


def test_the_publish_job_uses_only_pinned_actions(workflow):
    for step in workflow["jobs"]["publish"]["steps"]:
        uses = step.get("uses")
        if uses is None:
            continue
        assert PINNED.match(uses), f"publish: {uses} is not pinned to a commit"


def test_the_publish_waits_for_the_measurement(workflow):
    assert workflow["jobs"]["publish"]["needs"] == "measure"


def test_the_publish_stands_down_when_the_workflows_differ(workflow):
    # The guard is what keeps a ref that touches .github/workflows/ from spending a
    # nightly window on a push GITHUB_TOKEN can never make (#464).
    scripts = "\n".join(
        step.get("run", "") for step in workflow["jobs"]["publish"]["steps"]
    )
    assert "git diff --quiet FETCH_HEAD HEAD -- .github/workflows/" in scripts
    assert "GITHUB_STEP_SUMMARY" in scripts


def test_run_them_measures_every_project_that_can_declare_a_benchmark():
    # #586: it ran Text.Benchmarks alone, so StatsBenchmarks matched nothing and exited 0 while the
    # page still listed it. run_bounded finds each class's project among the ones the gate scans.
    sys.path.insert(0, str(WORKFLOWS.parents[1] / "tools"))
    import check_bench_map  # noqa: PLC0415
    import run_bounded  # noqa: PLC0415

    assert run_bounded.project_of("StatsBenchmarks") == "bench/Lodestar.Stats.Benchmarks"
    assert check_bench_map.declared_classes()["StatsBenchmarks"].parent.name == "Lodestar.Stats.Benchmarks"


def test_the_measurement_job_cannot_open_a_pull_request(workflow):
    # It runs the measured branch's own code; the token it holds is the smallest that
    # still lets it publish the wiki.
    assert workflow["jobs"]["measure"]["permissions"] == {"contents": "write"}


def _measure_step_names(workflow):
    return [step.get("name") for step in workflow["jobs"]["measure"]["steps"]]


def test_the_series_is_compared_before_tonight_joins_it_and_against_the_wiki(workflow):
    # docs/guides/nightly_run.md: compare, then record, both between the wiki clone (whose history carries
    # unmerged nights) and the wiki publish (which would put tonight into that history).
    names = _measure_step_names(workflow)
    order = [names.index(name) for name in (
        "Clone the wiki", "Report the ratios that moved", "Record tonight in the series",
        "Publish the page")]
    assert order == sorted(order), f"out of order: {names}"
    steps = {step.get("name"): step for step in workflow["jobs"]["measure"]["steps"]}
    assert "--wiki wiki" in steps["Report the ratios that moved"]["run"]
    assert "--wiki wiki" in steps["Record tonight in the series"]["run"]


def test_only_a_run_on_main_records_into_the_series(workflow):
    steps = {step.get("name"): step for step in workflow["jobs"]["measure"]["steps"]}
    assert steps["Record tonight in the series"].get("if") == "github.ref_name == 'main'"
    assert "if" not in steps["Report the ratios that moved"]


def test_the_series_travels_to_the_pull_request(workflow):
    upload = next(
        step for step in workflow["jobs"]["measure"]["steps"]
        if step.get("name") == "Hand the pages to the publish job")
    assert "bench/nightly/ratios.csv" in upload["with"]["path"]
    scripts = "\n".join(step.get("run", "") for step in workflow["jobs"]["publish"]["steps"])
    assert "bench/nightly/ratios.csv" in scripts
    assert workflow["jobs"]["measure"]["outputs"]["moved"] == "${{ steps.moved.outputs.moved }}"


def _publish_script(workflow) -> str:
    return "\n".join(step.get("run", "") for step in workflow["jobs"]["publish"]["steps"])


def test_the_pages_go_on_the_target_tip_before_the_workflows_are_judged(workflow):
    # Run 47509540573 measured main, main moved during it, and the measured commit's workflows
    # then differed from main's: the guard stood down on main and no pull request opened (#1897).
    script = _publish_script(workflow)
    tip = script.index('git checkout --quiet --force --detach FETCH_HEAD')
    assert script.index('git fetch origin "$TARGET_REF"') < tip
    assert tip < script.index("git diff --quiet FETCH_HEAD HEAD -- .github/workflows/")
    assert '[ "$TARGET_REF" != "main" ]' in script


def test_the_fallback_summary_stays_under_its_limit(workflow):
    # GitHub drops a step summary past 1,024 KB whole; that night's pages came to 2,880 KB (#1897).
    script = _publish_script(workflow)
    assert "wc -c)\" -le 900000 ]" in script


def test_a_night_merged_during_the_run_keeps_its_rows(workflow):
    # On the tip, tonight's copy of the series would replace one a night merged meanwhile had grown.
    script = _publish_script(workflow)
    assert "!seen[$0]' \"$series\" \"$stash/$series\"" in script
