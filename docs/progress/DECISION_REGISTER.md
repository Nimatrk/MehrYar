# MehrYar decision register

**Snapshot:** 2026-12-05. User explicitly approved all governance, architecture and structure items without additional instructions. Exact individual approval timestamps not available; sequence is known. PROP-001 separately approved with compatibility condition. Canonical decisions remain in their corresponding documents; this register indexes them. No MiniChat decisions included.

| ID | Title | Status | Record |
|---|---|---|---|
| GOV-01 | Development philosophy | Approved | Charter v1.0 |
| GOV-02 | Roles and responsibilities | Approved | Charter v1.0 |
| GOV-03 | Development methodology | Approved | Charter v1.0 |
| GOV-04 | Mentorship methodology | Approved | Charter v1.0 |
| GOV-05 | Documentation authority | Approved | Charter v1.0 |
| GOV-06 | Change management | Approved | Charter v1.0 |
| GOV-07 | Quality gates | Approved | Charter v1.0 |
| GOV-08 | Architecture philosophy | Approved | Charter v1.0 |
| DEC-001 | System architecture | Approved | Architecture v1.1 |
| DEC-002 | Internal architecture | Approved | Architecture v1.1 |
| DEC-003 | ASP.NET Core | Approved; amended by PROP-001, SDK/package checks passed; integration pending | Architecture v1.1 |
| DEC-004 | Golang | Approved | Architecture v1.1 |
| DEC-005 | Rust | Approved | Architecture v1.1 |
| DEC-006 | Persistence technology | Approved | Architecture v1.1 |
| DEC-007 | Data ownership | Approved | Architecture v1.1 |
| DEC-008 | Organizational isolation | Approved | Architecture v1.1 |
| DEC-009 | Identity and security | Approved | Architecture v1.1 |
| DEC-010 | Communication | Approved | Architecture v1.1 |
| DEC-011 | Frontend | Approved | Architecture v1.1 |
| DEC-012 | Repository | Approved | Architecture v1.1 |
| DEC-013 | Infrastructure | Approved | Architecture v1.1 |
| DEC-014 | Testing | Approved | Architecture v1.1 |
| DEC-015 | AI architecture | Approved | Architecture v1.1 |
| STR-001 | Repository organization | Approved | Structure v1.0 |
| STR-002 | Backend organization | Approved | Structure v1.0 |
| STR-003 | Module anatomy | Approved | Structure v1.0 |
| STR-004 | Dependency rules | Approved | Structure v1.0 |
| STR-005 | Vertical slices | Approved | Structure v1.0 |
| STR-006 | Module registry | Approved | Structure v1.0 |
| STR-007 | Go workspace | Approved | Structure v1.0 |
| STR-008 | Rust workspace | Approved | Structure v1.0 |
| STR-009 | Frontend structure | Approved | Structure v1.0 |
| STR-010 | Integration contracts | Approved | Structure v1.0 |
| STR-011 | Persistence structure | Approved | Structure v1.0 |
| STR-012 | Testing structure | Approved | Structure v1.0 |
| STR-013 | Documentation structure | Approved | Structure v1.0 |
| STR-014 | Naming conventions | Approved | Structure v1.0 |
| STR-015 | Skeleton creation | Approved | Structure v1.0 |
| PROP-001 | Modern Stable First and .NET 11 | Approved conditional; initial compatibility evidence recorded | Proposal record |

Links: [Charter](../governance/DEVELOPMENT_CHARTER_v1.0.md), [Architecture](../architecture/ARCHITECTURE_BASELINE_v1.1.md), [Structure](../architecture/MASTER_PROJECT_STRUCTURE_v1.0.md), [Proposal](../proposals/PROP-001-modern-stable-first.md).

## Supersession

DEC-003 original .NET 10 LTS → amended .NET 11 (PROP-001). Previous .NET 10 SDK installation retained. No other approved decision modified. This is a consolidated reconstruction; not a new approval event. Approval scope does not include specific authentication provider, exact package versions, production infrastructure, every domain boundary detail or future business rules.

## Deferred decisions (no DEC IDs assigned yet)

- Auth provider and first-party session strategy; role/action/record/field matrix; bootstrap administration; independent tenancy if needed.
- Internal ID types, code uniqueness, organization FK policy, data normalization and money/date/rounding details, policy effective dates, migration strategy and retention.
- Specific broker, object storage, Redis, CI host/remote privacy, deployment topology, dev-server configuration, production SLOs.
- Go/Rust workload selection, exact contracts, database transaction and ledger design, external provider contracts.
- Full M1 task decomposition, future roadmap dates and effort, AI model/hardware/use-case activation, MiniChat integration contract.

Use approved proposal workflow for material changes. Record date, proposer, decision context, alternatives, consequences, impacted artifacts and actual approval. Do not assign new formal decision IDs without documenting scope.
