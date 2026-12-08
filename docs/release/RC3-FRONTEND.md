# RC3 — Frontend refinement

RC3 is a source candidate based on RC2. The 91-table model, backend, database configuration and migration tooling are unchanged. Keep using the isolated RC2 development database instructions (or a new isolated database). No migration changes or production deployment are implied by this frontend revision.

## Changes
- Persian-first dark teal navigation, light operational workspace, restyled login, dashboard, table controls, forms and responsive layouts. All fonts are system fallbacks; no remote font or asset dependency added.
- 14 existing API-backed pages retained; 25 prototype pages remain excluded from navigation and routing. No new business operations or fake persistence.
- Dashboard counts derived from returned data; failure/loading states never imply zero records. Record lists and write actions are unavailable while the API is disconnected.
- Last successful data retrieval time, retry controls, distinct search-empty and database-empty states, accessible column labels, sticky table headers, and action-free print layout.
- Password visibility, API status error type and return to login on HTTP 401 during workspace load/save/archive. This does not implement the missing production identity system.
- Modal focus management, Escape, body scroll lock and confirmation before closing an edited form. Required fields and server validation remain in force.
- Existing backend constraints (including unsupported classroom edit/archive, annual financial calculations and unsupported grading method) remain enforced or excluded; the UI is not a substitute for authorization.

## Verification
The frontend TypeScript project check passed using the archived TypeScript dependencies. React was separately rendered in headless Chromium with a read-only synthetic API fixture. This fixture is not included in the release source. It does not validate real authentication, persistence or server business operations.
PASS: Login password visibility
PASS: 14 enabled pages on dashboard
PASS: 14 routes render table views
PASS: Search and reset
PASS: Unsaved-form confirmation and Escape
PASS: Offline hides data and disables writes
PASS: Retry restores data
PASS: Expired session returns to login
PASS: 390px mobile layout and navigation
Uncaught JS errors: 0

The normal Vite production build remains blocked by missing platform-specific Rolldown native bindings in the archived dependencies. Run npm ci and npm run build on a supported developer workstation with registry access. No .NET or PostgreSQL runtime verification was performed. The source candidate is not an installer and is not approved for real personal or financial data. Full keyboard/screen-reader review, real integration tests, security acceptance and completion of the 25 remaining business pages are outstanding.
