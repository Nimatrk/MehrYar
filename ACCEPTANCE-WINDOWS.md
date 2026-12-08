# Windows acceptance before release

Use this complete archive, not a mixed folder from an older package. Extract to a fresh directory, for example `C:\Users\Nima\Desktop\MehrYar-Acceptance`. Start Docker Desktop in Linux container mode. With the current user execution policy RemoteSigned, unblock only the scripts in this trusted extracted package, then run `Accept-MehrYar.ps1` or double-click `Accept-MehrYar.bat`.

```powershell
cd "C:\Users\Nima\Desktop\MehrYar-Acceptance"
Get-ChildItem -Path . -Recurse -File -Filter *.ps1 | Unblock-File
.\Accept-MehrYar.ps1
```

The launcher uses Windows PowerShell 5.1 and Docker Compose; no host Python, Node.js or .NET SDK required. Docker must be able to pull its Microsoft .NET and PostgreSQL images and restore NuGet packages. Choose a test-only password when prompted (20–128 printable ASCII characters). Do not share that password or the private `.env.acceptance` file. No account or hosting service is touched.

The launcher validates frontend checksums, builds one uniquely tagged Linux image, uses a fresh Compose project and database volume for each of two profiles, applies migrations, verifies physical schemas, requests the frontend assets, tests login and all 91 read endpoints and 39 page data endpoints, and exercises representative create/read/update/delete and FK guards, restart persistence, protected-write rejection, migration replay and hosted session revocation. The hosted profile uses loopback HTTP with synthetic Host/Origin and raw cookie handling in the test client; this tests server logic, **not actual HTTPS ingress**. The UI is real and the test records are synthetic, not simulated persistence. The local stack is retained for review; the hosted test stack is stopped on successful completion, not deleted. If an automated check fails, the release remains blocked. The local app may still open if its checks passed and only the hosted-profile checks failed.

The report is saved under `artifacts/acceptance/<run-id>/RESULT.txt`. It includes the unique image tag and image ID, local URL, project names, and actual passed/failed stages. Send the report and relevant console error text, redacted, not secrets. To stop the local stack without deleting data, use the generated `STOP-LOCAL.ps1` (from the run directory) or use Docker Desktop to stop that named project. To restart the same local stack, start its database, migration and app via Compose; never run `down -v` on data you want to keep. Each new acceptance run creates new isolated volumes and credentials; it does not resume a previous review database.

## Manual approval

- Log in and inspect all 39 submenus; check Persian labels, forms, error messages, navigation, responsive behavior and absence of developer notes.
- Use synthetic data to create related organization records, edit them and reload; check lookup selectors and delete/archive behavior where allowed.
- Exercise intended CRUD on the other writable entity types and specialized commands. The automated test is representative, not exhaustive: 61 types have CRUD/archive code; 30 are read-only or command-managed. Confirm these boundaries are appropriate.
- Test backup/restore and the intended hosting environment before using sensitive data. The local profile is not the public authentication configuration.
- Approval is separate: no release tag or deployment is created automatically. After approval, transfer the exact tested image (same platform) using Docker save/load or a private registry digest, provision the managed database and configure HTTPS, then perform live acceptance. Do not mix migration baselines.

## Verification of this package

See [the current release review](PHASE1-REVIEW.md) for Linux runtime results. Windows PowerShell 5.1 acceptance remains unverified.
