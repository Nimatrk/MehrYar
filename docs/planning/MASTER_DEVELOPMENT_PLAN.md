# MehrYar Master Development Plan — working baseline v1.0

**Status:** M0.1–M0.3 decisions approved, M0.4 accepted for development readiness, M0.5 accepted; M0.6 next. This document consolidates the agreed development path and proposes later milestones; no business feature task is approved for implementation merely by inclusion. No deadline, staffing estimate or production release date approved. Work one verified capability at a time.

## M0 — Engineering Foundations

| Stage | Goal and outcome | Current status |
|---|---|---|
| M0.1 | Development charter and governance | Approved decisions; local charter checksum passed; initial commit verified |
| M0.2 | Architecture and technology | Approved; .NET 11 amendment conditional compatibility |
| M0.3 | Master project structure | Approved; initial directory structure verified, future projects deferred |
| M0.4 | Development environment verification | Accepted for development; actual API/DB/frontend integration gates remain |
| M0.5 | Repository setup | M0.5.1–10 accepted; initial commit `698a12a` verified |
| M0.6 | Backend skeleton | Next; .NET host and minimal observable endpoint |
| M0.7 | Database foundation | Pending; dedicated PostgreSQL, local tooling, migration and integration verification |
| M0.8 | Frontend skeleton | Pending; React/TS/Vite, locale/RTL, backend connection |
| M0.9 | Tests and infrastructure | Pending; baseline CI, diagnostic/testing scripts and reproducibility |
| M0.10 | Foundation acceptance | Pending; validate all applicable criteria and outstanding conditions |

## Candidate subsequent roadmap (not an approved release schedule)

| Maturity layer | Scope | Dependencies and evidence |
|---|---|---|
| M1 business foundations | Source phase 1: Organization, Identity, People, ReferenceData, Academic, Finance configuration; allocate other initial inputs | Minimal scoped auth/audit; validated relational hierarchy; owner-approved requirements; first complete vertical slices |
| Core education and finance | Source phases 2,3,4,9 plus early phase 17 constraints; Inventory as needed | Course/offering/group/session model, atomic schedule checks, enrollment, payments/ledger, transfer/withdrawal, official attendance/grade records, payroll formula |
| Extended operations | 5,6,7,8,10,11,15,16 as dependencies allow | Identity/entitlements, reporting, communications, files, certification, B2B, verification adapters and dashboard definitions |
| Commercial ecosystem | 12,13,14 | Content rights/order/settlement, job privacy, CRM/loyalty rules, shared identity and finance |
| Intelligence and optimization | Local AI approved pilots, richer scheduling optimization and dashboards | Verified source data, permissions, AI security tests, owner sign-off, infrastructure |

The 17 phases are functional menus, not engineering sequence. Phase 17 basic conflicts precede or accompany scheduling; phase 15 checks may be needed earlier for finance/identity; phase 9 attendance/grades are not replaced by BI. Portals and reports follow authoritative capabilities. Go and Rust introduced at their first justified workload, not at an arbitrary milestone. AI model may never become authoritative. No assumption of microservices or Kubernetes by a particular date.

## Development sequencing rules

1. Resolve blocking source ambiguities at the feature gate; no need to delay M0 for all future finance decisions.
2. Define scope, ownership, business rules, acceptance examples, interfaces and data model for one slice; verify security and failure modes.
3. Implement and review with the user, use real tests, commit and update traceability. Keep a runnable main branch.
4. Reassess effort from measured throughput. Do not copy unsupported secondary draft timelines or test counts. Record deferrals so source requirements cannot disappear.

## Prioritized backlog / decision gates

| Priority | Work | Condition |
|---|---|---|
| Now | M0.6 API skeleton | Record M0.5 closure first; initial commit verified; no application projects yet |
| Next | M0.7 persistence, M0.8 frontend | MSF build/test gates; no real user data |
| Before M1 protected features | Role/scope and resource ownership, auth provider/session, audit, sensitive operation policy | DEC-008/009, REQ-14/15 |
| Before first business migration | Organization cardinality, code uniqueness, IDs, money/date/normalization, cross-module FKs | REQ-09 and persistence conventions |
| Before finance transactions | Receiving center allocation, withdrawal/payroll/discounts, callback rules and samples | REQ-02–08/10/16/17/18 |
| Before academic execution | Class states, conflict commit, grading policy, attendance/grade windows | REQ-11/12 |
| Before server deployment | Authorized access, resource budget, OS/network/secrets, backup/restore, nonproduction data | REQ-20–23 |
| Before AI pilot | Local gateway/isolation, classified data, use-case approval, 14 tests | DEC-015, REQ-24/25 |

## Development server transition

Current local Windows machine is sufficient. Jahad will provide a development-only server later. Keep configuration external, reproducible Compose and lockfiles, migration tooling, environment variables/secrets separated, and backups. Obtain server specs/credentials through authorized secure channels, define access and ownership, verify installation and network, establish deployment target, run synthetic-data migration and smoke tests, then switch only after acceptance. No public exposure or production use by default. Production architecture remains separately undecided.
