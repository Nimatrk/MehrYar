# Phase 1 RC1 source candidate

**Local, partial, not release accepted.** See [RC1 runbook](RUN-LOCAL-RC1.md), [release notes and blockers](docs/release/RELEASE-NOTES.md), and [39-page traceability](docs/release/PHASE1-TRACEABILITY.md). The following is the original historical engineering README, not a statement of current implementation status.

---

# MehrYar (مهریار) — engineering documentation baseline

**Snapshot:** 2026-12-05 • **Package:** v1.0 • **Project:** MehrYar • **Current task:** M0.5 accepted; M0.6 backend skeleton next

This is a consolidated engineering record of the project discussions, requirements reviews, explicit approvals, environment tests and engineering work completed to date. It is not application code, a release, a production-readiness certificate or approval of every future implementation detail. All decisions use the MehrYar namespace. MiniChat remains independent; nothing here merges or changes its official plan.

## Start here

| Document | Purpose |
|---|---|
| [Project status](docs/progress/PROJECT_STATUS.md) | Actual progress, current task, outstanding acceptance conditions |
| [Development charter](docs/governance/DEVELOPMENT_CHARTER_v1.0.md) | GOV-01–08, all approved |
| [Architecture baseline](docs/architecture/ARCHITECTURE_BASELINE_v1.1.md) | DEC-001–015; v1.1 incorporates PROP-001 |
| [Master project structure](docs/architecture/MASTER_PROJECT_STRUCTURE_v1.0.md) | STR-001–015, all approved; target vs initial tree |
| [Decision register](docs/progress/DECISION_REGISTER.md) | Approval history, effective decisions, traceability |
| [MSF amendment](docs/proposals/PROP-001-modern-stable-first.md) | Approved conditional .NET 11 amendment |
| [Source register](docs/requirements/source-register.md) | Primary document, secondary archives, authority, hashes and omissions |
| [Requirements analysis](docs/requirements/requirements-analysis.md) | Functional scope and cross-cutting business constraints |
| [Legacy draft assessment](docs/requirements/legacy-draft-assessment.md) | Conflicts, gaps and hazards in secondary technical material |
| [Requirement and rule register](docs/requirements/requirements-register.md) | Provisional REQ and INV IDs; not complete formal acceptance criteria |
| [Traceability matrix](docs/requirements/traceability-matrix.md) | 17 source phases to candidate modules, implementation gates |
| [AI boundary](docs/architecture/noafarid-security.md) | Local AI access model and source security acceptance tests |
| [Master development plan](docs/planning/MASTER_DEVELOPMENT_PLAN.md) | M0 plan, candidate M1/remaining roadmap and sequencing |
| [Phase 1 plan](docs/milestones/M1-business-foundations/MILESTONE.md) | Draft business foundation decomposition; requires review |
| [M0 milestone](docs/milestones/M0-engineering-foundations/MILESTONE.md) | Stage-level acceptance and tasks |
| [M0.5 task guide](docs/milestones/M0-engineering-foundations/tasks/M0.5-repository-initialization.md) | Exact current task, commands and verification |
| [Environment baseline](docs/engineering/development-environment.md) | Installed versions, actual test evidence, conditional checks |
| [Engineering conventions](docs/engineering/engineering-conventions.md) | Build, naming, Git, security, database and version policy |
| [Testing and quality](docs/engineering/testing-strategy.md) | Risk-based verification, DoR/DoD and test boundaries |
| [Risk register](docs/progress/RISK_REGISTER.md) | Open risks, severity, gates, proposed treatments |
| [Development log](docs/progress/DEVELOPMENT_LOG.md) | Decision and implementation chronology |
| [Glossary](docs/requirements/glossary.md) | Domain vocabulary and conceptual distinctions |
| [Source inventory](docs/requirements/source-inventory.md) | Exact archive contents and source heading index |

## How to use this package

1. The documentation baseline is committed. These documents consolidate the engineering discussions; they are not a byte-for-byte export of the chat or original sources.
2. The official local repository is initialized at `~/source/repos/MehrYar`, branch `main`, with initial commit `698a12a5f2d27c445adcf8e7f05a59108be4ba40` verified. Initial directories, 24 Markdown files and six root configuration files are verified. No official application project or runtime has been created yet.
3. Retain the original requirements and archives privately; do not commit them, raw diagnostic logs, secrets or real learner/financial data without authorization. The source register includes hashes so the inputs can be identified without distributing them.
4. M0.5.7 and M0.5.8 patches were applied and verified; all 23 README links passed. Initial commit contained 30 files and 2,032 inserted lines; the working tree was clean at verification. M0.6 is next. No remote, deployment, solution or business code has been verified.

## Status semantics

**Approved** means explicitly authorized by the user. **Source requirement** means documented in the original business source (conflicts still need resolution). **Proposed** means a design recommendation awaiting decision. **Verified** means supplied terminal output or inspected source supports the claim. **Conditional pass** means safe to proceed but named acceptance conditions remain. **Deferred** means intentionally not in the current task. This snapshot includes no claim of production readiness. See Project status for feature-level integration checks still pending.
