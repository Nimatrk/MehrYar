# Development Environment Baseline v1.0

**Snapshot:** 2026-12-05, user-supplied terminal evidence. **Status:** M0.4 accepted for development readiness; feature-level integration pending. Not a current external version audit. Package metadata is from reported registry commands; live DB/frontend integration still pending. Do not confuse installed version with independently verified latest supported version.

## Local host and infrastructure

| Item | Observed value | Assessment |
|---|---|---|
| CPU | Intel Core i7-1355U; 10 logical CPUs | Sufficient for initial workloads |
| RAM | 11.64 GiB total physical | Limited; avoid simultaneous unnecessary services |
| Storage | C: 103.47 GiB free; D: 30.44 GiB free | C: preferred; snapshot only |
| Windows | Enterprise reported Windows 10 name, version 2009, build 26300; WSL Windows 10.0.26300.9974 | x64 operational; exact release label ambiguous |
| PowerShell | Desktop 5.1.26100.9818 | Use compatible Windows PowerShell instructions |
| Virtualization | initial WMI flags False/False, later HypervisorPresent True, systeminfo hypervisor detected | Active; WSL2 and Docker smoke prove functionality; no BIOS/security changes |
| WSL | 3.0.5.0; kernel 6.18.58.1-1; docker-desktop running as WSL2 | WSL1 not supported, unnecessary |
| Docker Desktop | 4.97.0 (244584) | Operational |
| Docker Engine/client | 29.9.2, API 1.56, Linux amd64 context | Both operational |
| Compose | 5.6.1 | Installed; project compose not yet tested |
| Docker capacity | 6,022,193,152 bytes ≈ 5.61 GiB, 10 CPUs | Visible capacity, not current usage |
| Docker smoke | `docker run --rm hello-world` pulled and ran | Passed; image remains cached |

Existing resources from earlier experiments: stopped `mehryar-postgres` (postgres:17), `mehryar-keycloak-test` (Keycloak 26.8.2), `nostalgic_shirley` (Keycloak latest). Images include PostgreSQL 17 variants, .NET 11 alpine, Keycloak variants and prior dev images. Docker system df reported images 3.951 GB, containers 178.5 MB, volumes 98.3 MB, cache 566.1 MB. Preserve, do not prune or reuse automatically. No Keycloak selection approved. Dedicated Compose project and volume at M0.7. Native API/frontend, only required containers. No direct Windows PostgreSQL installation planned. Future Jahad server for development only; no specs or production decision.

## Backend and build toolchain

| Item | Observed / baseline | Status |
|---|---|---|
| Git | 2.56.0.windows.2; global main; commit identity configured | Verified, no private email recorded here |
| .NET SDKs | 10.0.302, 10.0.402, 10.0.403, 11.0.100 installed | Keep; repository global.json 11.0.100 latestPatch verified |
| .NET host / runtime | 11.0.0 x64; ASP.NET Core 11.0.0 installed (8/10 also installed) | Installed, console execution passed |
| TFM | net11.0 | Console build/run passed |
| EF Core / Npgsql EF | 11.0.0 / 11.0.0 | Restore/build passed, Npgsql driver and EF relational 11.0.0 resolved |
| EF Design / local dotnet-ef | 11.0.0 candidate; CLI absent | Local manifest and actual migration test M0.7 |
| Go | 1.27.4 windows/amd64, GOTOOLCHAIN auto, CGO_ENABLED=0 | Native executable built and ran; no config change |
| Rust | 1.100.1 stable MSVC confirmed; initially 1.100.0 | Build/run passed before and after update; later version check resolved rustup timeout |
| Rust components | Cargo 1.100.1, Clippy, rustfmt, std, docs, rustc; rustup 1.29.3 | Verified; MSVC linker works for smoke |
| HTTPS | Valid trusted localhost dev certificate confirmed | Passed; no cert thumbprints needed |
| dotnet-outdated | global 4.8.1 | Installed; optional, not part of reproducible project baseline |
| PostgreSQL | 19.0 candidate, `postgres:19.0-bookworm` proposed | Not pulled/started for official project; verify tag/support, volume layout and live provider compatibility M0.7 |

.NET console evidence: `dotnet new console --name DotNetSmoke --framework net11.0 --output DotNetSmoke` restored; build succeeded 3.1s, `dotnet run --no-build` → `Hello, World!`. Added Microsoft.EntityFrameworkCore and Npgsql.EntityFrameworkCore.PostgreSQL 11.0.0; both downloaded from NuGet and declared compatible; restore/build succeeded 1.5s, package list resolved requested versions plus EF Abstractions/Analyzers/Relational, Microsoft.Extensions.Caching.Memory/DI/Logging and Npgsql 11.0.0. No dependency conflict reported. Does not exercise actual EF API or database. Double `Set-Location DotNetSmoke` was harmless nested path error; successful subsequent build. NuGet vulnerability feed accessed, not a complete security audit.

## Frontend registry baseline

| Package/tool | Observed value | Status |
|---|---|---|
| Node.js | v26.14.0, win32/x64; prior LTS assessment | Operational |
| npm installed | 11.21.3; npm.ps1 executes | Operational |
| npm candidate | 12.2.3; engines `^22.22.2 || ^24.15.0 || >=26.0.0` | Pinned npx execution returned 12.2.3; global npm not replaced |
| React / React DOM | 19.3.1 / 19.3.1 | Registry candidate |
| TypeScript | 7.0.2 | Registry candidate, ecosystem build compatibility pending |
| Vite | 8.4.1; engines `^20.19.0 || >=22.12.0` | Node version matches |
| create-vite | 9.4.0; same Node engines | Candidate scaffolder |
| @vitejs/plugin-react | 6.3.1; vite `^8.0.0` | Vite peer range matches; other peer dependencies must be inspected at install |

React plugin reported peer entries oxc-transform-react >=0.152.0 <0.157.0, @rolldown/plugin-babel ^0.1.7 || ^0.2.0 || ^0.3.0, babel-plugin-react-compiler ^1.0.0. Do not assume all peers are required without metadata check. Full clean install, lockfile, TypeScript build and React runtime verification M0.8. No frontend packages installed into official project yet.

## IDE and tooling

Visual Studio Enterprise 2026 18.12.0 stable, web workload confirmed; Build Tools 18.12.1 stable, no reboot. Installation metadata expiration 2027-05-04; verify license/update status before relying on long-term access (not a confirmed subscription expiration). SSMS 22.8.0 installed for other work, not PostgreSQL requirement. VS Code 1.148.0 x64; C# Dev Kit 3.40.215, C# 2.160.4, Go 0.58.0, rust-analyzer 0.3.3130, PowerShell 2025.4.0, Markdownlint 0.63.1, Dependi 1.20.0 installed. Native IDE choice flexible. Recommend Visual Studio for C#, VS Code for Go/Rust/React/docs, one primary IDE at a time. Database client optional (DBeaver/pgAdmin candidates). No extra installations required for repo init.

## Verification commands / outstanding conditions

```powershell
rustc --version
cargo --version
npx --yes npm@12.2.3 --version
```

Observed: rustc 1.100.1, cargo 1.100.1, pinned npm 12.2.3. All three checks passed. Project-specific SDK pin verified in M0.5.4; local tool manifest remains M0.7; ASP.NET API runtime M0.6; real PostgreSQL integration M0.7; frontend dependency/runtime M0.8; fresh checkout and CI M0.9/10. Check current release/security status through official sources at installation/upgrade rather than treating this historical snapshot as always current. Prior support-policy/release-date claims were not independently rechecked in this document build. Exact source output for final tests in EVD-001 (private, hash in register). Existing temporary smoke directories are not project code.
