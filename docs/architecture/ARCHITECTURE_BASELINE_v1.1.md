# Architecture & Technology Baseline v1.1

**Status:** DEC-001–015 approved. DEC-003 amended by approved MehrYar PROP-001 (Modern Stable First / .NET 11), with dependency verification conditions. This document consolidates v1.0 and the authorized amendment. The diagram is a target, not a running system.

## Context and constraints

MehrYar is an institutional education management platform serving Jahad organizational units, centers, learners, instructors, employees, employers and public users. It must preserve cross-domain business integrity across academic planning, registration, finance, attendance, credentials, communications, reporting and later commercial services. Persian-first RTL, Solar Hijri user-facing dates, institutional scoped access, financial attribution, sensitive data and local AI are important constraints. The developer writes the code. Development starts on a Windows laptop; Jahad will provide a development-only server later. Production topology is unknown. All approved decisions are independent of MiniChat.

```mermaid
flowchart TD
  U[Admin / learner / instructor / employer / public portals] -->|HTTPS REST / SignalR| A[ASP.NET Core composition host]
  A --> M[Domain modules: organization, identity, academic, enrollment, finance and others]
  M --> D[(PostgreSQL: module-owned schemas)]
  M --> O[Transactional outbox when needed]
  O --> B[Durable broker when needed]
  B --> G[Go workers]
  M -->|gRPC when justified| R[Rust computation service]
  M --> T[Authorized AI gateway]
  T --> L[Isolated local نو آفرید model]
```

Only native API/frontend and local DB infrastructure are required in M0. No broker, Rust service, Go worker or AI runtime required on day one.

## DEC-001 — System architecture: modular monolith + specialized services

**Decision:** one initial ASP.NET Core deployment composed of explicit business modules, with independently deployable specialized Go/Rust components when justified. **Context:** strongly related domains require consistent state; one developer must avoid premature distributed-system overhead. **Alternatives:** traditional monolith (easy but boundaries blur), pure modular monolith (simpler but does not support all desired specialized workloads), microservices from day one (network, distributed consistency, deployment and tracing costs). **Consequences:** clear contracts, module ownership, dependency enforcement and incremental extraction; shared process/database initially means fault and deployment coupling. Extract services only for proven needs (throughput, isolation, ownership, independent deployment).

## DEC-002 — Internal architecture: pragmatic DDD, Clean Architecture, vertical slices

Use domain models and invariants, application use cases, infrastructure adapters and presentation endpoints. Dependencies point inward. Use CQRS selectively (command vs query responsibilities); it does not mandate separate databases or event sourcing. Organize application code by use case, not global command/handler buckets. Introduce domain events when meaningful. Domain must not depend on ASP.NET, EF Core or transport. Alternatives include plain CRUD layering (fine for simple lookups but insufficient for richer invariants) and full enterprise framework scaffolding (unnecessary upfront complexity). Explicitly avoid generic repositories, custom unit-of-work wrappers, MediatR or interfaces everywhere unless justified. Stronger boundaries in substantial modules entail more project references; STR-003 permits smaller structures with rationale.

## DEC-003 — ASP.NET Core authoritative business core (amended)

Original v1.0: .NET 10 LTS. Effective v1.1: .NET 11 / ASP.NET Core 11 under PROP-001, subject to compatibility verification. C# 15 selected direction; use stable target-framework default rather than preview. API hosts business operations, authorization, authoritative financial/academic rules, transaction orchestration and persistence. User already built a net11.0 console and restored EF Core/Npgsql 11.0.0 successfully. Alternative retained in history: .NET 10 if a blocker is discovered and a change is approved. No existing product code migration required. Verify API, DB migrations and frontend integration in their tasks; do not claim these have passed. Pin SDK with global.json. Exact patch updates follow MSF.

## DEC-004 — Go asynchronous/concurrent workloads

Go is selected for jobs and suitable concurrent/network workloads: notification delivery, provider synchronization, scheduled reporting, document pipelines or selected network services. Add real worker modules at the first justified workload, not stubs. Jobs carry explicit versioned payloads, idempotency keys, correlation and authorization context where appropriate; retries, timeouts, dead-letter handling, graceful shutdown, metrics and recovery required. Workers do not directly update arbitrary module-owned data or reimplement official financial/academic rules. Alternatives: in-process .NET background jobs for small workloads, Go independently when operational benefits justify cost. No mandatory broker yet.

## DEC-005 — Rust specialized computation

Use Rust for meaningful graph, scheduling, optimization or specialized computation candidates. Prerequisite cycle detection, conflict/alternative-slot engines and large reconciliation are candidates, not mandated services. Routine organization CRUD and referential integrity belong to C#/PostgreSQL. Pure deterministic computational libraries can sit behind a gRPC host; input/output contracts, error handling, resource limits and test vectors required. The core retains authoritative data and final commit checks. A successful solver result is not a reservation. Alternative .NET implementation acceptable when no justified benefit; do not distribute simple logic merely for language usage.

## DEC-006 — Persistence: PostgreSQL + EF Core Code First

PostgreSQL is the relational system of record, EF Core maps and migrates module-owned data. Candidate PostgreSQL 19.0, Npgsql EF Core 11.0.0 and EF Core 11.0.0; package restore/build passed, PostgreSQL runtime not tested. No database server version or connection string is yet applied to project. Alternative database choices rejected for initial baseline because of existing requirements and approved relational stack. Version control migrations and check generated SQL; no uncontrolled production startup migrations. Use real PostgreSQL in tests rather than assuming in-memory provider proves relational behavior.

## DEC-007 — Data ownership

Initially one database, separate logical schemas and module-owned DbContexts and migration histories. Cross-module writes through explicit use cases/contracts; read models/approved query paths for reporting. Explicit cross-module transaction decisions for atomic workflows; do not assume events replace atomicity. Cross-module FKs require ownership and lifecycle review. Separate receiving center from current enrollment/beneficiary allocation. Enforce referential consistency for unit/center/building/classroom and scoped references. Trade-off: shared DB operational simplicity but schema discipline and architecture tests required; future extraction needs deliberate migration.

## DEC-008 — Organizational isolation

Approved initial assumption: one institutional ecosystem with units and centers, not automatically separate SaaS tenants. Tenant is an independent security/isolation boundary; organizational unit and center are business hierarchy; scope is authorized responsibility. Organization-wide administrators and scoped unit/center roles may coexist; authorized reporting and transfers must not bypass scopes. Multiple independent institutions would require separate requirements and architectural design before implementation. This is not permission to build unrestricted cross-center queries. Verify scope server-side, including exports, reports, attachments, webhooks and real-time subscriptions. No independent-tenant column policy approved yet.

## DEC-009 — Identity and security

Shared Person distinct from UserAccount and business profiles. A person may participate as learner, instructor, staff or employer representative. Use established authentication mechanisms (ASP.NET Core Identity or compatible provider); no custom password cryptography. Keycloak was experimented with but not selected. Effective permissions, role grants, organizational/record scopes, resource ownership, delegation bounds, revocation and sensitive-operation checks enforced by server. Browser session choice (secure HttpOnly cookies vs tokens/IdP) is still to be decided; evaluate CSRF, XSS, SSO, session revocation and external clients. Never trust actor IDs or scopes supplied by request bodies. No default national-ID passwords and no plaintext password SMS: short-lived single-use activation and user-selected password before release (source security revision). Log auditable changes without secrets or unneeded personal data. Separate public endpoints (login, verified callbacks, minimal certificate verification) from authenticated and authorized operations.

## DEC-010 — Communication contracts

REST/HTTPS and OpenAPI for browser/clients, SignalR for real-time updates, in-process module contracts, gRPC for justified Rust workloads, durable jobs/events for asynchronous workloads, authenticated/verified provider callbacks, restricted internal AI API. Version contracts and define ownership. For reliable async processing: persist business operation and outbox atomically, relay through durable delivery, process idempotently; account for duplicate/late delivery, crash after send, retries/dead letters and observability. RabbitMQ is a candidate when warranted, not mandatory at M0. Synchronous business operations should not depend on unnecessary remote services. Timeouts and error boundaries required. Never interpret missing/unknown provider result as success.

## DEC-011 — Frontend

React + TypeScript, Vite, feature-oriented organization, Persian-first RTL and i18n. React Router, TanStack Query, React Hook Form, Zod and Tailwind are candidates pending compatibility/use-case selection. Use backend OpenAPI as authoritative contract, generate types/client when useful. Client-side validation is UX only; server authorizes and enforces invariants. Central session handling, permission-aware UI, loading/empty/error states, accessibility, date and money formatting, Persian/Arabic normalization, typed errors. Original HTML prototypes guide visual and workflow requirements; simulated JS state is not production logic. Exact frontend versions in environment baseline are candidates until clean install/build/test.

## DEC-012 — Monorepo

One Git repository for source across languages, contracts, infrastructure, tests, scripts, docs. Independent native build systems and lockfiles, coordinated changes, common root configuration and workflows. No separate frontend repo by default. Keep generated output, credentials and confidential originals out of Git. See approved structure. Costs: larger checkout and CI path management; use component-specific verification without hiding integration breakage.

## DEC-013 — Progressive infrastructure

Local first: Windows-native apps, Dockerized PostgreSQL, Git, Compose, automated CI and structured logs. Redis, RabbitMQ, object storage, reverse proxy, advanced telemetry and Kubernetes introduced only with justified need. Jahad-provided development server is future stage, not production and not current dependency. Server OS, architecture, access, capacity, network, secrets, backup and deployment details are unverified. Separate development/staging/production configuration. Avoid mutable production image tags, unsafe startup migrations and unreviewed deployment. No real user/financial data in development without explicit policy.

## DEC-014 — Testing

Risk-based unit/domain, real PostgreSQL integration, API/auth, architecture and contract tests; targeted E2E and concurrency/recovery tests. Proposed tools xUnit, Testcontainers, Playwright, Vitest/Testing Library, native Go testing and Cargo test. Tool/package choices subject to MSF compatibility. Tests accompany vertical slices; coverage counts are not evidence of correctness. Verify failed auth, stale state, duplicate payment callback, simultaneous reservation, unauthorized export/attachment and error states. Actual tests determine completion, not secondary archive claims.

## DEC-015 — AI architecture

نو آفرید is isolated local inference behind a trusted authorization and data-minimization gateway. No direct operational DB/filesystem, credentials, direct financial/academic/permission writes, message sending or cloud fallback. The system retrieves only authorized fields, validates output and rechecks recipient scope; humans perform official operations in normal authorized workflows. Treat documents/tickets/resumes as untrusted data; fail closed for permission/source failure; core remains available if AI is down. Detailed 14 source acceptance tests in [AI boundary](noafarid-security.md). Model, hardware, runtime, privacy policies, use-case approvals and implementation deferred.

## Cross-cutting baseline and design gates

| Concern | Direction / remaining gate |
|---|---|
| Identifiers | Separate internal IDs and business codes; exact ID types and uniqueness scopes pending |
| Money | Exact arithmetic in Rial; rounding/toman display, ledger and accounting integration need approval |
| Time | UTC instants; explicit local civil dates, Solar Hijri calendar, center timezone/cutoff and holiday rules |
| Concurrency | Optimistic versions plus transactional constraints/reservations; idempotency for retries |
| Audit | Trusted actor, timestamp, operation, reason, correlation, authorized correction; retention policy pending |
| Security | Scope + ownership + action checks at server, no user-supplied authority; secret management and data classification pending |
| Reporting | Authoritative numeric computation and explicit filters, date basis and freshness; unknown ≠ zero |
| Operations | Structured logging, health checks, bounded timeouts, diagnostics; backup and restore later verified |

The chosen architecture does not resolve every source ambiguity. The current task is repository initialization, not building every module. See risk register and provisional business requirements before implementing a feature.
