# MehrYar — end-user UI release audit

## Scope and design decisions
The narrowed local CRUD scope is retained. The source preserves the 9 groups, 39 submenu routes, all 91 typed entity route registrations, 47 generic writable record types, 14 dedicated CRUD/archive types, and 30 read-only/command-managed types. No backend source files changed. The new interface does not upgrade the underlying authorization, database, integration, or workflow implementation.

## End-user presentation
- Removed requirements summaries and rule/backlog panels from the rendered workspace, including technical UI instructions, developer notes, service limitations written as engineering commentary, schema-qualified table names and raw English field headings.
- Localized all 91 manifest table labels and all 192 distinct registered field names. Translated known statuses and enum choices while retaining the original API values. Free-form user-entered values are not translated.
- Related information appears as concise tabs on desktop and a selector on narrow screens. Record tables display relevant business fields; identifiers and version metadata stay in requests, not ordinary record displays. Existing foreign-key names are requested through the authenticated single-record endpoint; missing names are identified without inventing values. Two survey answer option FK selectors were added based on the documented composite relationships. The database still enforces the question/option relationship; the selector is not a full dependent filter.
- Modal record editors, localized status display, date/time inputs, Persian numeral normalization for numeric inputs, current-page search and sorting, favorites, keyboard navigation, consistent empty/loading states, and a product favicon.
- Kept actionable validation and permission messages. Replaced raw English/mixed-language technical service errors with concise Persian messages. Kept the local-only synthetic-data warning on login and honest read-only and unavailable-operation messages. The separate HTML preview explicitly identifies fixture data and rejects writes.

## Actual verification
- TypeScript app and tooling compilation checks passed.
- Static CRUD and source checks passed: 91 typed routes, 39 menu IDs and ordering, 9 groups, 25 service views, 38 command contracts. Existing table IDs, write permissions, types and all submenu associations unchanged. Backend source byte-for-byte identical to the preceding CRUD candidate.
- Chromium read-only fixture tests: all 39 routes, both existing business and related-record views, 91 page/table associations (77 unique added/audit tables), 47 unique generic create dialogs, visible technical-copy checks, sorting/filtering, favorite shortcuts, keyboard search, empty state, modal creation/view, rejected-write feedback, Escape, and 390px mobile navigation/viewport overflow. No uncaught JavaScript errors observed in the desktop fixture run. Screenshots reviewed. The fixture is external to the release source.

## Limitations and release gates
- The optimized Vite production build remains blocked by the recovered dependency environment: the executable shim is not executable here and invoking Vite directly reports a missing native Rolldown binding. Fresh dependency restoration is required on a supported build host. No compiled release bundle is claimed.
- No .NET/PostgreSQL/Docker runtime is available here; real authenticated HTTP CRUD, reference lookup and persistence are not verified. All 30 protected/read-only types retain their previous behavior. Browser tests use synthetic data, not a physical database. The audit does not guarantee all possible business values, screen-reader behavior, or every browser/viewport.
- Current-page filtering/sorting is not a server-wide search; foreign-key column sorting is disabled rather than sorting invisible identifiers. Date/time inputs use the browser's local timezone and are converted to UTC for the relevant APIs. Public deployment remains blocked; no real personal or financial data should be entered in this local candidate.
- The original source, original database definitions, previous packages, and official release roadmap are preserved. No deployment, release tagging, or live database changes were made.
