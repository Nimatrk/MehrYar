# Secondary draft review and reconciliation

**Status:** Findings from earlier reviews, with archive inventory rechecked for this package. This is not a new exhaustive audit, and snippets have not been compiled. Primary requirements retain authority. Validate each finding against exact source when implementing.

## Inventory reconciliation

SRC-002 contains 17 Persian UI specs and 17 HTML prototypes. Prior review counted 195 open items; prototypes simulate state with HTML/Tailwind/JS and do not establish production API/security or persistence. SRC-003 contains 117 Markdown files: 21 root files, 5 CI/CD guides, 17 phase structure files, 1 Phase 1 step guide and 73 actual phase task files. Phase task counts: 4,3,4,3,4,5,5,5,0,5,5,5,5,5,5,5,5. The root index is not an implementation task. Previous review found 78 planned tasks including five Phase 9 placeholders; claims of 85 tasks and production-ready verification are not substantiated by delivered files. There is no runnable app or actual test/CI/deployment evidence in these archives. Exact inventory is in source-inventory.md.

## Critical reconciliation findings

| Area / source | Earlier finding | Required treatment / gate |
|---|---|---|
| `PHASE_9/PHASE_9_PROJECT_STRUCTURE.md` vs SRC-002 phase 9 | Technical draft calls phase 9 advanced reporting/BI (templates, pivot/filter, scheduled exports/import), no task files; original is physical attendance/grades | Preserve original scope; map BI separately if approved; AcademicRecords needed for certification and dashboard |
| `PHASE_1/TASK_1.1_ORG_STRUCTURE.md`, `TASK_1.2_FINANCIAL_CONFIG.md`, `TASK_1.3_REFERENCE_DATA.md`, `TASK_1.4_USER_PERMISSIONS.md` | Four tasks do not exhaust primary initial-input menus | Trace each capability and explicitly allocate/defer; no implicit deletion |
| Task 1.1 Rust graph validation | Fixed hierarchy doesn't need graph RPC; untyped integer IDs conflate node kinds; handler validates an edge it doesn't create | C# domain plus typed relational FKs/constraints; graph algorithm only justified for genuine graphs |
| Task 1.1 actor and FK design | Actor from request; unit/center/building identifiers can disagree; cascading classroom-change deletion threatens audit | Derive actor from trusted context, scope-aware constraints and retention review |
| Task 1.2 finance | Masking annotations not encryption; early reconciliation Rust dependency | Secret manager/key policy, encryption when recoverable; no service dependency without workload |
| Task 1.3 reference data | Global generic table lacks scope/effective dates/type distinctions; separate frontend repo conflicts monorepo | Design lookup vs hierarchical classification vs policy vs enum; align structure |
| Task 1.4 auth | User/grant/center lookup may omit requested unit/membership; JWT RS256 checklist vs HMAC code and config key mismatch; permission method signature/wildcard mismatch; delegation unclear | Threat model, explicit scope/resource checks, positive/negative authorization tests, choose authentication later |
| Task 1.4 endpoints | Blanket JWT requirement conflicts public login/callback/verification endpoints | Classify public vs authenticated vs scoped/privileged endpoints; protect each appropriately |
| Phase 2 Rust schedule check | Check → DB write → Rust registration risks race and state divergence | Database authoritative atomic reservation and recheck; pure computation service |
| Phases 2/3/6 finance | Transfer wording conflicts fixed receiving center | Distinguish obligation/beneficiary allocation from immutable receipt center, reversals and audit; owner clarification |
| Payment examples | Check-then-write, gateway binding, out-of-order callback, concurrency | Unique idempotency keys, verify provider/amount/order, monotonic state and atomic ledger/outbox; test duplicate/late/failure |
| Wallet/payroll | Concurrent balance update; missing authoritative compensation formula | Ledger and transactional constraints; exact amount/rounding; owner formula before payroll |
| Phase 7 messaging `MarkMessageRead` | Earlier review found message lookup by ID without visible participant/recipient authorization | Validate chat/message relationship and membership; test unauthorized IDs, attachments, subscriptions; reconcile phases 7/8 |
| Rust services | Global five candidate services (prerequisite, scheduling, quiz scoring, payroll/reconciliation); conflicting Phase1 ValidateDag vs Phase2 DetectCycle; extra SLA/file/PDF services not global | Versioned contracts and actual workload decisions; no speculative services |
| Go workers | Empty loop/stub and overlapping C# broker responsibilities | Explicit job ownership, outbox, broker/worker retry and shutdown, no arbitrary DB writes |
| Global project tree | One global API Domain/Application/Infrastructure/Features can couple modules | Approved module ownership, vertical slices and contracts |

## Bootstrap and operations findings

`CREATE_PROJECT_CORE_AND_FOUNDATIONS.md` and CI/CD guides use Bash-centric scaffolding and unverified versions. Previous inspection identified incorrect `WebApplicationBuilder.CreateBuilder` use; missing auth registration/middleware and unfinished tenant filtering; old separate MediatR DI package with newer MediatR; source mount over `/app` hiding published binary; Rust stub exits and Go unused import/idle loop; frontend unpinned versions/version-sensitive Tailwind; Cargo.lock ignored for deployable executable; claimed health JSON not configured; startup migrations conflict CI-controlled migrations; Compose omits services local guide expects. Kubernetes rollout uses mutable tags and deploy-before-migration patterns, `dotnet ef` on runtime-only image. These are review findings, not test results; resolve through fresh implementation and smoke tests, not wholesale copy-paste.

## Reconciliation strategy

Use approved .NET 11/MSF, module boundaries, monorepo, local-first infrastructure. Start from empty Git repo, native host/frontend, dedicated Docker database, explicit migration tool. Do not copy entire older scaffold. Treat frontend prototypes as visual/workflow references. No arbitrary test-count targets: real PostgreSQL integration, API authorization, concurrency, contracts, recovery and E2E prove behavior. Secondary timelines range from 6–8 months to 36–40 or 80 weeks and multi-year estimates; team assumptions vary. No solo delivery date approved. Track scope and capacity empirically. Resolve risks before affected tasks, not all before repository initialization.
