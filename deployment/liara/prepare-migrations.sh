#!/bin/sh
# Build-only EF migration generation. No production database is contacted or changed.
set -eu
cd "${SOURCE_ROOT:-/src}"
export Deployment__Profile=Local
export ConnectionStrings__Organization='Host=127.0.0.1;Port=55437;Database=mehryar_rc5;Username=mehryar;Password=design-time-only'
project=src/backend/MehrYar.Api/MehrYar.Api.csproj
root=src/backend/MehrYar.Api
out=${MIGRATION_OUTPUT:-/migration-export}
mkdir -p "$out/sql"
dotnet tool restore
dotnet build "$project" --no-restore -c Release

# Export the immutable migrations compiled into this release.
for dir in Modules/Organization/Persistence/Migrations Modules/Catalog/Migrations Modules/Phase1Data/Migrations; do
  mkdir -p "$out/$root/$dir"
  cp "$root/$dir/"*.cs "$out/$root/$dir/"
done
dotnet run --project "$project" --no-build -c Release --no-launch-profile -- --check-model

for spec in \
  'OrganizationDbContext 01-organization.sql' \
  'CatalogDbContext 02-catalog.sql' \
  'Phase1DbContext 03-phase1-data.sql'; do
  set -- $spec
  dotnet ef migrations script --idempotent --context "$1" --project "$project" --startup-project "$project" --configuration Release --no-build --output "$out/sql/$2"
done
(cd "$out" && find src sql -type f -print | sort | xargs sha256sum > SHA256SUMS)
echo 'Exported all three migration source sets and idempotent SQL. Review before any application. No live DB was changed.'
