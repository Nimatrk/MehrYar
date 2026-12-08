# Master Project Structure v1.0

**Status:** STR-001–015 explicitly approved without amendments. The tree describes the target. Initial directory structure, 24 Markdown documents and six engineering configuration files were verified in M0.5.2–4; initial commit `698a12a` verified; no solution or application projects yet. Directories are introduced incrementally. See [project status](../progress/PROJECT_STATUS.md) for live checkpoint.

## STR-001 — Monorepo organization

```text
MehrYar/
├── src/
│   ├── backend/
│   │   ├── MehrYar.Api/
│   │   ├── BuildingBlocks/
│   │   └── Modules/
│   ├── frontend/mehr-yar-web/
│   ├── workers/go/
│   └── services/
│       ├── rust/
│       └── noafarid/
├── contracts/{protobuf,events,openapi}/
├── tests/{backend,contracts,e2e}/
├── infrastructure/{docker,database,observability,deployment}/
├── scripts/{development,database,verification}/
├── docs/
│   ├── requirements/
│   ├── governance/
│   ├── architecture/
│   ├── decisions/{architecture,business}/
│   ├── planning/
│   ├── proposals/
│   ├── milestones/
│   ├── engineering/
│   └── progress/
├── .github/workflows/
├── MehrYar.sln
├── Directory.Build.props
├── Directory.Packages.props
├── global.json
├── .editorconfig
├── .gitignore
├── .gitattributes
├── .env.example
├── compose.yaml
├── README.md
└── CHANGELOG.md
```

Braces denote sibling directories, not literal names. `MehrYar.sln` is the approved naming convention; exact creation command/format should be checked against .NET 11 tooling before M0.6 (do not assume CLI defaults). Native build systems remain independent. Git tracks files, not empty directories. Avoid meaningless placeholders. Do not initialize nested Git repositories.

## STR-002 — Backend organization

`MehrYar.Api` is executable composition root: `Program.cs`, configuration, middleware, DI, module registration, endpoint registration, health and global error mapping. Business rules belong to modules. `BuildingBlocks/` may contain `MehrYar.BuildingBlocks.Domain`, `.Application`, `.Infrastructure` only when real shared primitives or utilities arise. No common folder containing all business entities, no speculative framework, no dependency from shared technical components to domains.

## STR-003 — Module anatomy

Substantial module template (Organization example):

```text
Modules/Organization/
├── MehrYar.Modules.Organization.Domain/
│   ├── Units/
│   ├── Centers/
│   ├── Buildings/
│   └── Classrooms/
├── MehrYar.Modules.Organization.Application/
│   ├── Units/{CreateUnit,UpdateUnit,GetUnit,ListUnits}/
│   ├── Centers/
│   ├── Buildings/
│   └── Classrooms/
├── MehrYar.Modules.Organization.Infrastructure/
│   └── Persistence/{Configurations,Migrations}/
├── MehrYar.Modules.Organization.Contracts/
└── MehrYar.Modules.Organization.Presentation/Endpoints/
```

Domain owns rules and behavior; Application orchestrates use cases and ports; Infrastructure implements persistence/adapters; Contracts exposes stable cross-module interfaces/DTOs/events; Presentation maps HTTP and handles transport concerns. Smaller modules may use a compact layout with justified boundaries. Do not multiply empty projects to match the illustration.

## STR-004 — Dependency rules

```mermaid
flowchart TD
  Host --> Presentation
  Host --> Infrastructure
  Presentation --> Application
  Infrastructure --> Application
  Infrastructure --> Domain
  Application --> Domain
  Application --> Contracts
  Domain --> DomainPrimitives[Minimal approved domain primitives if needed]
```

| Allowed | Forbidden |
|---|---|
| App → Domain | Domain → EF Core, ASP.NET, infrastructure |
| Presentation → App | App → API host or transport implementation |
| Infrastructure → App/Domain | Business module → another module's internal entities, DbContext or tables for writes |
| Module → explicitly exposed external module Contracts | Circular references; BuildingBlocks → business modules |
| Host → registration/adapter entry points | Host implementing business invariants |

Use project references plus architecture tests and review. A module's public contract may not expose its EF entities. Cross-module reads and relational integrity need explicit decisions.

## STR-005 — Vertical slices

A feature folder such as `Application/Units/CreateUnit/` may contain `CreateUnitCommand.cs`, `CreateUnitHandler.cs`, `CreateUnitValidator.cs`; queries use equivalent structure. Endpoint → authorize actor and resource scope → application use case → domain invariants → persistence adapter → response/error mapping. Validate request shape at boundary and business invariants in domain. Do not rely on client or handler naming to guarantee security. CQRS is selective; no requirement to use MediatR or separate read databases.

## STR-006 — Approved candidate module registry

| Group | Module | Responsibility |
|---|---|---|
| Foundation | Organization | Units, centers, buildings, classrooms and facilities |
| Foundation | Identity | Accounts, authentication, permissions, scopes, grants |
| Foundation | People | Person and business profiles |
| Foundation | ReferenceData | Configurable classifications, lookup data |
| Foundation | Academic | Catalog, courses, terms, grading policy |
| Foundation | Finance | Bank/payment config, transactions, ledger and financial rules |
| Core | Scheduling | Groups, sessions, availability, reservations |
| Core | Enrollment | Placement, registration, transfer/withdrawal |
| Core | Contracts | Employer contracts and instructor compensation |
| Core | AcademicRecords | Attendance, official grades, outcomes |
| Core | Inventory | Books, stock and sales |
| Extended | Learning | LMS, content, exams, assignments |
| Extended | Certification | Eligibility, issuance, revocation, verification |
| Extended | Communications | Messaging, notifications, delivery |
| Extended | Helpdesk | Tickets, assignments, escalation |
| Extended | Workplace | Tasks, meetings, collaboration |
| Extended | Reporting | Reports, metrics, dashboard read models |
| Extended | Verification | Identity/financial verification workflows |
| Commercial | CustomerRelations | Leads, loyalty, referrals, retention |
| Commercial | ContentCommerce | Digital products, orders, entitlements, settlements |
| Commercial | Employment | Vacancies, applications, career services |

These are logical candidate boundaries, not 21 microservices or committed phase schedules. Employer portal consumes core contracts/finance/records; portals are presentation boundaries, not duplicate databases. نو آفرید is a separate controlled service capability, not business data owner. MiniChat integration contract is deferred; no change to MiniChat's official plan.

## STR-007 — Go workspace

```text
src/workers/go/
├── go.work                    # when multiple modules justify it
├── notification-worker/
│   ├── cmd/worker/main.go
│   ├── internal/{application,transport,providers}/
│   ├── go.mod
│   └── go.sum
└── report-worker/             # future candidate
```

Native `_test.go` tests beside implementation. Independent builds, explicit contracts, idempotent jobs, no direct arbitrary module writes. Pin toolchains when first actual worker is created. Do not create a worker that only prints/blocks forever.

## STR-008 — Rust workspace

```text
src/services/rust/
├── Cargo.toml                 # workspace
├── Cargo.lock
├── crates/
│   ├── prerequisite-engine/{Cargo.toml,src/lib.rs}
│   └── scheduling-engine/
└── services/
    └── computation-server/{Cargo.toml,src/main.rs}
```

Separate pure computation from network transport and service lifecycle. Native unit/integration tests. Commit Cargo.lock for deployable components; pin stable toolchain through `rust-toolchain.toml`. Actual crates/services deferred to justified workloads. Do not let service maintain competing authoritative reservation state.

## STR-009 — Frontend

```text
src/frontend/mehr-yar-web/
├── public/
├── src/
│   ├── app/{routing,providers,layouts}/
│   ├── features/{organization,identity,people,finance,academic}/
│   ├── shared/{components,api,hooks,utilities,types}/
│   ├── localization/{fa,en}/
│   ├── styles/
│   └── main.tsx
├── package.json
├── package-lock.json
├── tsconfig.json
└── vite.config.ts
```

A feature may contain `api/`, `components/`, `hooks/`, `pages/`, `schemas/`, `types/`, `index.ts`. Keep shared UI technical, avoid global dumping ground. Persian-first locale and RTL, accessibility, typed API contracts, no client authority over permissions or finance. Exact libraries and frontend tooling verified M0.8.

## STR-010 — Cross-language contracts

`contracts/protobuf/mehr-yar/{prerequisite,scheduling}/v1/`, `contracts/events/{notifications,reporting}/`, `contracts/openapi/` are illustrative paths. Version and own contracts; validate schema compatibility in CI. Backend endpoints generate authoritative OpenAPI; generated clients must be reproducible and checked for drift. Protobuf fields must not be silently renumbered/reused. Events have stable ID/version and processing semantics. No independent competing hand-written API definition.

## STR-011 — Module-owned persistence

One PostgreSQL DB. Candidate initial contexts/schema names: OrganizationDbContext → `organization`, IdentityDbContext → `identity`, PeopleDbContext → `people`, FinanceDbContext → `finance`, AcademicDbContext → `academic`, ReferenceDataDbContext → `reference_data`. Each owns configurations, migrations and separate migration history. Cross-module FKs and transaction boundaries require explicit design. No other module directly updates its tables. Explicit migration application and validation. Names and actual persistent types to be designed before first business migration.

## STR-012 — Testing

```text
tests/
├── backend/
│   ├── MehrYar.ArchitectureTests/
│   ├── MehrYar.Api.IntegrationTests/
│   ├── Organization/
│   │   ├── MehrYar.Modules.Organization.UnitTests/
│   │   └── MehrYar.Modules.Organization.IntegrationTests/
│   └── Identity/
├── contracts/
└── e2e/
```

Go/Rust/frontend native tests in own workspaces. Risk-based tests for domains, real PostgreSQL, API authorization, cross-module dependencies, contracts, E2E and concurrency. No empty test projects solely for shape.

## STR-013 — Documentation

Version-controlled requirements source register/glossary/requirements/rules/traceability, charter, architecture baseline and structure, decisions, proposals, master plan/roadmap/backlog, milestone and task specs, engineering conventions and progress/status/risk/log. This package consolidates some planned files to avoid empty duplication, e.g. rules in requirements-register and roadmap/backlog in master plan. Split them when useful. Preserve original sources privately; confirm authorization before committing raw material. Trace source → REQ/BR → decision → task → code/test → evidence/status.

## STR-014 — Naming

Product/project `MehrYar`, C# namespace `MehrYar.Modules.Organization.Domain`, types PascalCase (`OrganizationalUnit`), async methods `CreateUnitAsync`, PostgreSQL `snake_case` (`organizational_units`), REST lowercase kebab case (`/api/v1/organizational-units`, illustrative), Go lowercase packages, Rust crates kebab-case/functions snake_case, React PascalCase components and camelCase functions, infra dirs lowercase kebab-case. Internal IDs separate from business codes; code uniqueness not invented.

## STR-015 — Incremental skeleton

Initial M0 includes Git, docs, API host, database connection, React shell, initial tests and local infra. Create build files as needed: `global.json`, `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig`, `.gitignore`, `.gitattributes`, `.env.example`, `compose.yaml`, README. Root `.config/dotnet-tools.json` for local tools. Actual solution/API created M0.6; persistence M0.7; frontend M0.8; CI M0.9. Go/Rust workspaces, broker, object storage, AI and Kubernetes wait for meaningful requirements. See [M0.5 task guide](../milestones/M0-engineering-foundations/tasks/M0.5-repository-initialization.md) for immediate directory creation.
