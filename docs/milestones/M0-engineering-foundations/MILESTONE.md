# M0 — Engineering Foundations

**Status:** In progress. Goal: reproducible minimal development platform and documentation before substantive domain features. M0.1–M0.3 approved; M0.4 accepted for development readiness; M0.5.1–10 accepted; initial commit verified. M0.6 next. No feature code, solution or database deployment verified yet.

## Stage acceptance

| Stage | Deliverable | Acceptance evidence / next work |
|---|---|---|
| M0.1 | Charter | Explicit GOV-01–08 approval; local charter checksum matched |
| M0.2 | Architecture | Explicit DEC-001–015, PROP-001 approval; .NET 11 dependency conditions tracked |
| M0.3 | Structure | Explicit STR-001–015; initial structure verified; future projects deferred |
| M0.4 | Environment | Go/Rust/.NET build/run, Docker run, trusted HTTPS, Git main, Rust/Cargo 1.100.1 and npm 12.2.3 execution; live integration tracked |
| M0.5 | Repository | Initial docs/config and both patches verified; README links passed; root commit `698a12a` verified; see detailed M0.5 guide |
| M0.6 | API skeleton | Choose solution format with CLI check; create minimal ASP.NET net11.0 host, app config, dev HTTPS, error handling/health/OpenAPI baseline; build/run/request tests; no business rules in host |
| M0.7 | Persistence | Dedicated Compose project/database/volume, localhost binding, no reused experimental DB, local EF CLI, reviewed first technical migration where justified, real connection/transaction/restart persistence tests |
| M0.8 | Frontend | Select project-specific npm (candidate execution passed), scaffold pinned React/TS/Vite, check peer deps, clean install/lockfile/build, Persian RTL/layout and API connection; no actual business feature yet |
| M0.9 | Testing and infra | Relevant unit/API/PG integration/architecture tests, CI on actual selected host, deterministic build/restore, no secrets, baseline logging and developer scripts |
| M0.10 | Foundation acceptance | Fresh checkout setup, pinned toolchains and lockfiles, build/test and API/UI/DB smoke, no data leakage, docs and Git clean; resolve or explicitly defer remaining non-blockers |

The exact task breakdowns after M0.5 remain proposals to refine. Do not create all future components just to satisfy an architecture diagram. Do not imply CI exists until workflow runs. Confirm actual .NET CLI and package compatibility at implementation, not just registry metadata.

## M0.4 subtask status

M0.4.1 system/hardware passed (Windows product-name/version ambiguity nonblocking); M0.4.2 Git/.NET passed; M0.4.3 Go/Rust compile passed; M0.4.4 Node/npm operational; M0.4.5 Docker/WSL passed; M0.4.6 IDE/tools passed with EF local tool deferred and HTTPS trust subsequently verified; M0.4.7 version checks passed for readiness; M0.4.8 accepted for development. Actual API/DB/frontend integration remains gated in M0.6–8. See [environment baseline](../../engineering/development-environment.md) for exact evidence and carryovers.

## M0 exit criteria

Approved docs stored and traceable; repository clean and commit(s) reviewed; project SDK resolved and stable; reproducible builds; API and UI start correctly and communicate; local database initialized and persistent with explicit migrations; tests cover baseline behavior and actual database; local configuration/secrets isolated; no dependency on future Jahad server, Go/Rust worker, Redis/broker or AI; known risks logged, no blocking defects for first business slice. Only then complete M0.10.
