using Microsoft.EntityFrameworkCore;
using MehrYar.Api.Modules.Organization.Persistence;
using MehrYar.Api.Modules.Catalog;
using MehrYar.Api.Modules.Phase1Data;
using Npgsql;

namespace MehrYar.Api.Modules;

// Schema shape, migration state and connectivity checks; not full business acceptance.
internal static class ReleaseReadiness
{
    private static HashSet<(string Schema, string Table, string Column)> ExpectedColumns(params DbContext[] contexts) =>
        contexts.SelectMany(db => db.Model.GetRelationalModel().Tables)
            .SelectMany(t => t.Columns.Select(c => (t.Schema ?? "public", t.Name, c.Name)))
            .ToHashSet();

    internal static void RequireMigrationModels(OrganizationDbContext org, CatalogDbContext catalog, Phase1DbContext phase1)
    {
        if (!org.Database.GetMigrations().Any(m => m.EndsWith("_ReleaseAudit", StringComparison.Ordinal)) ||
            !catalog.Database.GetMigrations().Any() || !phase1.Database.GetMigrations().Any())
            throw new InvalidOperationException("Generate and review all three RC5 migration sets first.");
        foreach (var db in new DbContext[] { org, catalog, phase1 })
            if (db.Database.HasPendingModelChanges()) throw new InvalidOperationException("Migration snapshot is out of sync: " + db.GetType().Name);
        var count = ExpectedColumns(org, catalog, phase1).Select(c => (c.Schema, c.Table)).Distinct().Count();
        if (count != 91) throw new InvalidOperationException("RC5 expected exactly 91 mapped business/audit tables; found " + count);
    }

    internal static async Task RequireReadyAsync(OrganizationDbContext org, CatalogDbContext catalog, Phase1DbContext phase1, CancellationToken ct)
    {
        if (!await org.Database.CanConnectAsync(ct)) throw new InvalidOperationException("RC5 database connection failed.");
        foreach (var db in new DbContext[] { org, catalog, phase1 })
        {
            var known = db.Database.GetMigrations().ToHashSet(StringComparer.Ordinal);
            var applied = (await db.Database.GetAppliedMigrationsAsync(ct)).ToHashSet(StringComparer.Ordinal);
            if (!known.SetEquals(applied)) throw new InvalidOperationException("Missing or unexpected applied migrations: " + db.GetType().Name);
        }
        await using var connection = new NpgsqlConnection(org.Database.GetConnectionString());
        await connection.OpenAsync(ct);
        await using var command = new NpgsqlCommand("""
            SELECT n.nspname, c.relname, a.attname
            FROM pg_catalog.pg_class c
            JOIN pg_catalog.pg_namespace n ON n.oid = c.relnamespace
            JOIN pg_catalog.pg_attribute a ON a.attrelid = c.oid
            WHERE c.relkind IN ('r', 'p') AND a.attnum > 0 AND NOT a.attisdropped
              AND n.nspname NOT IN ('pg_catalog', 'information_schema')
            """, connection);
        await using var reader = await command.ExecuteReaderAsync(ct);
        var found = new HashSet<(string, string, string)>();
        while (await reader.ReadAsync(ct)) found.Add((reader.GetString(0), reader.GetString(1), reader.GetString(2)));
        if (!ExpectedColumns(org, catalog, phase1).IsSubsetOf(found)) throw new InvalidOperationException("RC5 database is missing one or more mapped tables or columns.");
    }
}
