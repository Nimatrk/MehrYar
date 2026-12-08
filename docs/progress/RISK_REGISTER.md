# Risk register — initial working assessment

**Status:** All entries open unless explicitly mitigated by evidence. Severity is a proposed engineering prioritization, not a measured risk score or formally accepted organizational risk. RISK-001–020 preserve earlier themes; RISK-021–025 extend the working register. Review owners and due gates before relevant task. Do not interpret risk identification as proof of exploitable code in the official repository (no official application code exists).

| ID | Severity | Risk | Proposed mitigation | Gate |
|---|---|---|---|---|
| RISK-001 | High | Phase 9 mismatch | Restore attendance/grades mapping; do not replace with BI | Before AcademicRecords |
| RISK-002 | High | Missing Phase 1 coverage | Map all initial inputs and approve deferrals | Before M1 approval |
| RISK-003 | Critical | Scope/authorization bypass | Trusted actor, scoped resource checks, deny/revoke/delegation tests | Before protected slices |
| RISK-004 | Critical | Inconsistent organization FKs | Typed hierarchy and constraints; test invalid cross-center relationships | Before first migration |
| RISK-005 | High | Auth contract inconsistencies | Choose provider/session, reconcile legacy JWT and permission examples | Before auth |
| RISK-006 | Critical | Payment correctness | Owner rules, provider verification, atomic idempotent ledger/adjustments | Before transactions |
| RISK-007 | Critical | Scheduling race | Authoritative DB reservation and atomic conflict checks | Before scheduling |
| RISK-008 | High | Rust contract drift | Versioned proto and pure deterministic computation; contract tests | Before Rust service |
| RISK-009 | Medium | Premature services | Require meaningful workload; no mandatory empty workers | Ongoing |
| RISK-010 | High | Duplicate messaging / ACL | One canonical communication boundary; participant and recipient tests | Before chat |
| RISK-011 | High | Old scaffold build failures | Fresh incremental net11.0 build; no wholesale copy | M0.6 |
| RISK-012 | High | Migration rollout | Controlled migrations, reviewed SQL, recoverable deployment | M0.7 / deploy |
| RISK-013 | High | Cross-module ownership erosion | Contracts, schema ownership, architecture tests | M0.6 onward |
| RISK-014 | High | Missing provider contracts | Secure sandbox/docs, error/unknown states and quotas | Before integrations |
| RISK-015 | Medium | Unknown deployment topology | Dev server specs and security; separate production decision | Before transition |
| RISK-016 | High | Version incompatibility | MSF checks; actual builds/DB/frontend; no latest tags | M0.7/8 |
| RISK-017 | Medium | Unreliable timelines/counts | Use real backlog, measured throughput, no unsupported deadline | Planning |
| RISK-018 | High | Persian date/money/text handling | Explicit locale/calendar/units/normalization and test vectors | Before domain model |
| RISK-019 | High | Unsupported readiness claims | Evidence-based task status, no production stamp from docs | All gates |
| RISK-020 | High | Incomplete traceability | Source→requirement→task→test matrix; track approved deferrals | Before each feature |
| RISK-021 | High | AI data exposure/authority | DEC-015 local gateway, isolation and 14 acceptance tests | Before AI pilot |
| RISK-022 | Medium | Local resource / old Docker conflicts | Only required containers, dedicated volume/project, monitor RAM and ports | M0.7 |
| RISK-023 | High | Confidential sources / personal data in Git | Private storage, sanitization, review staged diff and access | Before commit/push |
| RISK-024 | Medium | Initial tool version checks (mitigated) | Rust/Cargo 1.100.1 and npm 12.2.3 execution verified; pin and recheck when introduced | Before workload |
| RISK-025 | High | Missing legacy/NFR/retention policy | Owner decisions, data classification and recovery requirements | Before real data/deploy |

## Status updates

Virtualization initial diagnostic concern closed for container execution (hypervisor, WSL2, hello-world). Git default branch closed. .NET 11 package-level compatibility passed, but live DB/API/frontend remain untested. Rust/Cargo 1.100.1 confirmed; npm 12.2.3 candidate execution passed. RISK-024 initial checks mitigated, project-specific pins remain workload tasks. Prior Docker data preserved. M0.5 accepted; no confirmed blocker to starting M0.6. RISK-016 remains open until actual API, DB and frontend integration checks. Critical/high business risks are blockers to affected features, not necessarily repository initialization.
