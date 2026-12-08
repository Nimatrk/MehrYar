using MehrYar.Api.Modules.Phase1Data;
using MehrYar.Api.Modules.Catalog;
using MehrYar.Api.Modules.Organization.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace MehrYar.Api.Modules;
public sealed class OrganizationDesignFactory : IDesignTimeDbContextFactory<OrganizationDbContext>
{
    public OrganizationDbContext CreateDbContext(string[] args) => new(new DbContextOptionsBuilder<OrganizationDbContext>().UseNpgsql(ReleaseConnection.Get(), p => p.MigrationsHistoryTable("__ef_migrations_history", "organization")).Options);
}
public sealed class CatalogDesignFactory : IDesignTimeDbContextFactory<CatalogDbContext>
{
    public CatalogDbContext CreateDbContext(string[] args) => new(new DbContextOptionsBuilder<CatalogDbContext>().UseNpgsql(ReleaseConnection.Get(), p => p.MigrationsHistoryTable("__ef_migrations_history", "catalog")).Options);
}
public sealed class Phase1DesignFactory : IDesignTimeDbContextFactory<Phase1DbContext>
{
    public Phase1DbContext CreateDbContext(string[] args) => new(new DbContextOptionsBuilder<Phase1DbContext>().UseNpgsql(ReleaseConnection.Get(), p => p.MigrationsHistoryTable("__ef_migrations_history", "phase1_data")).Options);
}
internal static class ReleaseConnection
{
    internal static string Get() => Validate(
        Environment.GetEnvironmentVariable("ConnectionStrings__Organization"),
        Environment.GetEnvironmentVariable("Deployment__Profile") ?? "Local",
        Environment.GetEnvironmentVariable("Deployment__DatabaseHost"),
        Environment.GetEnvironmentVariable("Deployment__DatabaseUser"));

    // Separate secret values are safer than manually interpolating a connection string.
    internal static string BuildCloud(IConfiguration config)
    {
        var host = config["Deployment:DatabaseHost"];
        var user = config["Deployment:DatabaseUser"];
        var password = config["Deployment:DatabasePassword"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password) ||
            !int.TryParse(config["Deployment:DatabasePort"] ?? "5432", out var port) || port is < 1 or > 65535)
            throw new InvalidOperationException("Set the private database host, user, password and port in runtime configuration.");
        var mode = config["Deployment:DatabaseSslMode"] ?? "VerifyFull";
        if (mode is not ("Prefer" or "VerifyFull")) throw new InvalidOperationException("DatabaseSslMode must be Prefer or VerifyFull.");
        var cs = new Npgsql.NpgsqlConnectionStringBuilder
        {
            Host = host, Port = port, Database = "mehryar_crud_cloud", Username = user, Password = password,
            SslMode = mode == "VerifyFull" ? Npgsql.SslMode.VerifyFull : Npgsql.SslMode.Prefer
        };
        return cs.ConnectionString;
    }

    internal static string Validate(
        string? connectionString,
        string profile = "Local",
        string? expectedHost = null,
        string? expectedUser = null)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings__Organization is required.");

        var cs = new Npgsql.NpgsqlConnectionStringBuilder(connectionString);

        if (profile is "Liara" or "LiaraCrud" or "PortableCrud")
        {
            // This target guard is for controlled migration/inspection only.
            // It is not a substitute for Liara private networking or database ACLs.
            if (string.IsNullOrWhiteSpace(expectedHost) ||
                string.IsNullOrWhiteSpace(expectedUser) ||
                !string.Equals(cs.Host, expectedHost, StringComparison.OrdinalIgnoreCase) ||
                cs.Host.Contains(",", StringComparison.Ordinal) ||
                cs.Database != (profile == "Liara" ? "mehryar_phase1" : "mehryar_crud_cloud") ||
                cs.Username != expectedUser ||
                cs.Port is < 1 or > 65535 ||
                string.IsNullOrWhiteSpace(cs.Password))
            {
                throw new InvalidOperationException(
                    "Hosted database target validation failed. Configure the exact private database host, the dedicated database for this profile, database user, port and secret.");
            }

            return cs.ConnectionString;
        }

        if (profile == "LocalContainer")
        {
            if (cs.Host != "postgres" || cs.Port != 5432 || cs.Database != "mehryar_crud_release" || cs.Username != "mehryar" || string.IsNullOrWhiteSpace(cs.Password))
                throw new InvalidOperationException("Local container requires isolated postgres:5432/mehryar_crud_release.");
            return cs.ConnectionString;
        }

        if (profile != "Local")
            throw new InvalidOperationException("Unknown deployment profile.");

        if (cs.Host != "127.0.0.1" ||
            cs.Port != 55437 ||
            cs.Database != "mehryar_rc5" ||
            cs.Username != "mehryar" ||
            string.IsNullOrWhiteSpace(cs.Password))
        {
            throw new InvalidOperationException(
                "RC5 local profile requires 127.0.0.1:55437, database mehryar_rc5, user mehryar and a configured password.");
        }

        return cs.ConnectionString;
    }
}
