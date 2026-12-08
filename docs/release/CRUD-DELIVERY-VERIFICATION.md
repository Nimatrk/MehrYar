# CRUD delivery verification

## Scope
This package is based on the exact `MehrYar-CRUD-Refined-UI-source.zip` archive. All original 39 submenu IDs and ordering, 91 table models, 38 explicit commands and 47 generic + 14 dedicated entity write paths were preserved. 30 tables remain read-only or command-managed. No actual provider integration, payment confirmation, login activation for business account records, or simulated business operation is added.

## Changes
- Removed 156 unused requirement/form description metadata entries from the runtime frontend configuration; no requirement exposition in normal UI. Kept historical requirements documents.
- Login confirmation now requires a successful real session endpoint after login. Non-JSON/malformed successful responses are not accepted as business success. Reports' related-record screens cannot show write controls. Clearly identify roles/account definitions that do not grant login access; no fake account activation or published links.
- Real single-operator cloud login and PostgreSQL session digest persistence added. Every authenticated cloud request checks session expiry/revocation, account status and current credential fingerprint. Logout revokes server-side session. Protected fields are not exposed through CRUD. HTTPS-only cookie, request origin and host checks, CSP, HSTS and rate limit included. This is not a full identity provider or multi-user authorization implementation.
- Preserve the original enterprise Liara startup gate. New LiaraCrud profile targets a fresh dedicated DB, not prior RC records. Stable migration IDs for the frozen initial model; one replica, opt-in migration, PostgreSQL advisory lock across migration contexts. Local edition also uses a new isolated DB/volume.
- Added Liara environment and deployment templates, credential generation, Docker startup and real HTTP/database acceptance automation. No external service or cloud account accessed.

## Authoring-environment checks executed
- `python scripts/verify-source.py`: PASS (39 menus, 25 restored views, 38 commands, 91 tables, no fixture fetch override).
- `python scripts/verify-crud-source.py`: PASS (91 typed route registrations, CLR/manifest agreement, secret field exclusion; 47 generic CRUD / 14 dedicated / 30 protected/read).
- `node node_modules/typescript/bin/tsc -b --force`: PASS using recovered frontend dependency files.
- Offline Chromium smoke using transpiled actual source and production React modules, no fake API responses: PASS for login render, refusal to enter workspace without the API, Persian labels, mobile layout and no uncaught JavaScript errors. Browser navigation to local server was blocked by the host; test used in-memory content with no successful API responses. This is not a production Vite build or authenticated UI runtime test.
- Shell syntax, Python compilation and configuration JSON/YAML validation: see the accompanying validation log.
- Vite optimized build: FAIL/BLOCKED, missing Linux Rolldown native binding in recovered Windows dependencies. Registry DNS unavailable.
- C# Release compilation, generated migration execution, physical PostgreSQL creation, full CRUD transactions and deployment: NOT EXECUTED successfully (.NET SDK, Docker and PostgreSQL unavailable). The acceptance scripts and workflow are delivered for real execution, not evidence that these gates passed.

## Before release approval
Run automated acceptance and the per-entity CRUD matrix for required writable records; inspect live Liara HTTPS/host behavior and private DB connection; verify real browser interactions, backup/restore and security controls. Use only non-sensitive information in this single-operator profile. The exact stable initial migration baseline must be committed after review before later changes. Never reuse IDs for modified migrations. No actual Liara URL, billing plan, DB instance or deploy result exists yet.
