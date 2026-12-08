# MehrYar — Phase 1 CRUD acceptance candidate

**Reviewed single-operator release candidate.** See [verified fixes, test coverage and outstanding deployment checks](PHASE1-REVIEW.md).

One portable Linux application image, a separate PostgreSQL database, and a Persian RTL frontend. The existing source provides 39 submenus, 91 relational table definitions, 61 CRUD/archive entity types and 30 protected/read-only or command-managed types. This is the restricted single-operator CRUD edition, not the complete enterprise automation product. Use only authorized, non-sensitive test data.

## Start here — Windows acceptance

1. Extract the complete ZIP into a new directory; do not merge it into an old Phase1 folder.
2. Start Docker Desktop in Linux container mode.
3. In PowerShell, from the extracted directory, run:

```powershell
Get-ChildItem -Path . -Recurse -File -Filter *.ps1 | Unblock-File
.\Accept-MehrYar.ps1
```

Trust the package before unblocking it. The launcher builds the actual container image, provisions isolated local and hosted-profile PostgreSQL databases, runs real HTTP smoke tests and opens the local app for manual review if the local gates pass. Choose a test-only password. No cloud account is used. See [acceptance details](ACCEPTANCE-WINDOWS.md).

Read the generated `artifacts/acceptance/<run-id>/RESULT.txt`. Keep the test data and exact image ID for review. Do not share the private `.env.acceptance` file. Stop the review instance using the generated `STOP-LOCAL.ps1`; it does not delete database volumes. The optional `Stop-OldAcceptance.ps1` lists earlier acceptance projects by default, and can stop only a named project with `-Project`. It does not remove any containers, images or data.

## Release and hosting — only after acceptance

1. Pass local automated tests and manual UI/CRUD review.
2. Fix defects, rerun the gates and obtain explicit owner approval.
3. Freeze the accepted image and migration artifacts; tag the approved CRUD release v1.0.0.
4. Deploy to Liara or another compatible container host, then verify HTTPS, database persistence and backup/restore.

- [Portable deployment and operations](docs/release/PORTABLE-OPERATIONS.md) — commands are run from the project root.
- [Liara deployment adapter](README-LIARA.md) — deferred until approval.
- [Database inventory and verification](database/README.md).
- [Scope and operation coverage](database/CRUD-COVERAGE.md).

The `src/`, `deployment/`, `database/`, Dockerfile, Compose configurations and verification tools are retained. The compiled frontend assets are included and checked by SHA-256. No mock service is used for acceptance. The old RC launchers and top-level runbooks have been removed from this delivery copy; historical architecture and engineering records remain under `docs/`. Earlier complete archives remain unchanged.

For the packaged Linux amd64 image, run `docker load -i MehrYar-linux-amd64.tar.gz`. From the extracted source directory, run `sh scripts/run-acceptance.sh --image mehryar-crud:portable` to exercise the exact image with disposable PostgreSQL databases.
