# PROP-001 — Modern Stable First (MSF) and .NET 11

**Namespace:** MehrYar only. **Status:** Explicitly approved, conditional on dependency compatibility verification. **Affected decision:** DEC-003. **Baseline change:** architecture v1.0 → v1.1. **User approval wording:** “Approve MehrYar PROP-001: adopt Modern Stable First and .NET 11, subject to dependency compatibility verification. Continue M0.4.”

## Motivation

Greenfield project, no application code at decision time; user wants current technologies and long-lived enterprise engineering practice. Prefer the latest stable compatible release within each ecosystem, not the latest indiscriminately. Prior discussion compared .NET 10 LTS vs .NET 11 STS, with reported support horizon parity and current provider availability. Those external release-policy findings are historical discussion, not revalidated in this documentation package. Local terminal evidence is the controlling proof of installation and build compatibility. Recheck vendor support/security status at upgrades.

## Approved policy

Modern (prefer current stable generation); stable (no preview, nightly, beta, alpha as baseline); supported (maintenance and security updates); compatible (validate actual dependencies and runtime); reproducible (pin toolchains and lockfiles); evolvable (controlled upgrades, tests, review, rollback). Use latest Node LTS; latest supported Go/Rust stable; latest compatible PostgreSQL stable; maintained stable frontend and third-party packages. Avoid uncontrolled `latest` tags for deployments. Do not force updates merely because a version is newer if compatibility or support conditions fail.

## Alternatives evaluated

- Retain .NET 10 and existing policy: mature, already installed, less early-release risk; forfeits current .NET 11 direction.
- Modern Stable First but keep .NET 10 LTS: possible conservative choice, not selected.
- Adopt .NET 11/MSF with verification: selected by user. No application migration effort, but newer libraries may have breaking changes or incomplete support.

## Change and evidence

| Item | Original | Effective/candidate | Evidence/status |
|---|---|---|---|
| SDK | 10.0.403 proposed | 11.0.100 repository baseline | Installed, net11.0 console built and ran; global.json verified with latestPatch and no prerelease |
| Target framework | net10.0 | net11.0 | Verified console target |
| Language | C# 14 direction | C# 15 direction | Use stable SDK default; specific language features not tested |
| ASP.NET Core | 10 | 11 | Runtime installed; API skeleton test M0.6 |
| EF Core / Npgsql | 10-compatible | 11.0.0 pair | Both restored and build succeeded; DB not exercised |
| PostgreSQL | older draft/version 17 experiment | 19.0 candidate | Live validation pending M0.7; not independently approved as a version-specific decision |
| npm | 11.21.3 installed | 12.2.3 candidate | Registry engines match; pinned npx execution returned 12.2.3; global npm not replaced |

## Acceptance and fallback

SDK selection in repo and initial console/package restore/build passed. Remaining gates: actual API build/start/health, local tool manifest, real PostgreSQL connection/migrations/transactions, frontend clean dependency install/build and no unresolved dependency incompatibilities. Rust/Cargo 1.100.1 confirmed; npm 12.2.3 execution passed. The approval condition remains in force for actual integration. If a candidate fails, inspect the cause, choose compatible stable version or revisit decision through the charter. Do not silently downgrade DEC-003. Scope does not change module boundaries, business rules or other approved decisions. Implementation of the amendment is in progress, not fully verified.
