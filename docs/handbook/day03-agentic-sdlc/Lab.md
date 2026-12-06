# Day 03 — Practice: Establish CI quality gates

[Theory](README.md) · [Progress tracker](../outline.md)

**Status:** Implemented and verified in PR CI

## Summary

Understand how independent build and test evidence protects the main branch.

## Business story

Actual project case: A developer opens a pull request. The code looks reasonable, but nobody knows whether it builds or works against PostgreSQL. Relay issue #11 addressed this problem by introducing automated CI.

## Purpose of the day

Understand how independent build and test evidence protects the main branch. The business value is a more reliable, evidence-driven engineering workflow.

## Business problem

Prevent unverified engineering changes from merging.

## Implementation and investigation steps

1. Inspect issue #11 and PR #13.
2. Examine workflow and test reports.
3. Reproduce build/test in isolated environment.

## Acceptance criteria

- All tests pass, repository tests are not skipped, human authorizes merge.

## Verification and evidence



## Day 3 practical lab — Continuous integration and engineering quality gates

### Objective and actual execution

[Issue #11](https://github.com/agent-crafts/Relay/issues/11) defined the requirements and acceptance criteria for automated validation of Relay. [PR #13](https://github.com/agent-crafts/Relay/pull/13) implemented the workflow and corrected outdated regression assertions. The owner authorized the merge after successful CI. The issue was closed as completed.

Atlas, Forge and Sentinel were configured as specialized architect, developer and reviewer agents. The actual repository changes were performed through ChatGPT's GitHub integration under human direction, not by autonomous Relay agents. This distinction matters: role configuration does not establish tool access or automated orchestration.

### Implementation and isolation

The implemented workflow is [ci.yml](../../../.github/workflows/ci.yml). It runs on pull requests targeting main, uses Ubuntu 24.04 and .NET 10, grants contents read permission, cancels superseded runs for the same PR and limits execution to 20 minutes. A disposable PostgreSQL 17 service is provisioned for each job. Both database connection variables target that service; no production credentials are required.

The following commands are excerpts from the implemented workflow:

```bash
dotnet restore Relay.slnx
dotnet tool restore --tool-manifest dotnet-tools.json
dotnet build Relay.slnx --no-restore
dotnet ef database update --no-build --project src/Relay.Infrastructure --startup-project src/Relay.Web --connection "$RELAY_TEST_POSTGRES"
dotnet test Relay.slnx --no-build --logger trx
```

The workflow also generates an idempotent migration script before applying migrations, checks that both connection variables match, verifies at least seven repository tests passed, and uploads TRX reports even on failure. The service container is removed after execution. Database isolation is a job-level boundary; individual repository tests also use transactions and independent test data where applicable.

### Evidence-driven regression analysis

| Run | Passed | Failed | Skipped |
|---|---:|---:|---:|
| [1](https://github.com/agent-crafts/Relay/actions/runs/47638046352) | 56 | 3 | 0 |
| [2](https://github.com/agent-crafts/Relay/actions/runs/47638426064) | 58 | 1 | 0 |
| [3](https://github.com/agent-crafts/Relay/actions/runs/47639376178) | 59 | 0 | 0 |

The first run exposed obsolete toast selectors after consolidation into the shared notification component. Tests were updated to expect the actual data-toast attribute while retaining role and message checks. The second run exposed obsolete roster edit/delete links after management actions moved to the agent profile. The corrected test verifies the profile link, absence of edit/delete links on cards, presence of those links on the profile, and playground entry points on both surfaces. Existing lifecycle operations remain tested.

The final run verified all 59 tests, including seven PostgreSQL repository tests, and published results. PR #13 was squash merged as commit 198abc7 and issue #11 was closed. The merged revision itself has not been independently rerun.

### Governance and remaining risks

A required Build and test status check on main, with no bypass and up-to-date branches, was recommended to the owner. Ruleset enforcement was not independently verified. CI is implemented; continuous deployment is outside this lab. The logs also reported known vulnerabilities in HtmlSanitizer 9.0.892 and AngleSharp 0.17.1, plus deprecated action runtime warnings. These remain outstanding and passing tests do not establish security.

**Key lesson:** Agents propose, systems verify, and humans govern. Execution evidence is stronger than an unverified model claim, but a passing suite establishes only the checks actually performed.

