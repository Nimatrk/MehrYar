using MehrYar.Api.Modules;
using MehrYar.Api.Modules.Phase1Data;
using MehrYar.Api.Modules.Audit;
using System.Net;
using Microsoft.AspNetCore.DataProtection;
using MehrYar.Api.Modules.Crud;
using Npgsql;
using System.Security.Claims;
using System.Threading.RateLimiting;
using MehrYar.Api.Modules.Catalog;
using MehrYar.Api.Modules.Organization.Endpoints;
using MehrYar.Api.Modules.Organization.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

// Local and restricted cloud CRUD configurations; enterprise deployment remains gated.
if (args.Contains("--hash-password-stdin"))
{
    var password = Console.ReadLine();
    if (password is null || password.Length < 16 || password.Length > 1024) throw new InvalidOperationException("Password must be 16 to 1024 characters.");
    Console.WriteLine(new PasswordHasher<string>().HashPassword("bootstrap-admin", password));
    return;
}
if (args.Contains("--hash-password"))
{
    Console.Error.WriteLine("Enter a unique password (at least 16 characters):");
    var chars = new List<char>();
    while (true) { var key = Console.ReadKey(true); if (key.Key == ConsoleKey.Enter) break; if (key.Key == ConsoleKey.Backspace) { if (chars.Count > 0) chars.RemoveAt(chars.Count - 1); } else if (!char.IsControl(key.KeyChar)) chars.Add(key.KeyChar); }
    if (chars.Count < 16) throw new InvalidOperationException("Password too short.");
    Console.WriteLine(new PasswordHasher<string>().HashPassword("bootstrap-admin", new string(chars.ToArray())));
    chars.Clear(); return;
}
var builder = WebApplication.CreateBuilder(args);
var profile = builder.Configuration["Deployment:Profile"] ?? "Local";
if (profile is not ("Local" or "LocalContainer" or "Liara" or "LiaraCrud" or "PortableCrud")) throw new InvalidOperationException("Unknown deployment profile.");
// RC5 is intentionally not an Internet release. Do not remove this gate until
// real identity, resource-scoped authorization and cloud security are accepted.
// A config flag must not be sufficient to activate the development bootstrap login publicly.
if (profile == "Liara" && !args.Contains("--check-model") && !args.Contains("--migrate"))
    throw new InvalidOperationException("Liara release blocked: RC5 bootstrap authentication and incomplete workflows are not approved for public deployment.");
var cloudCrud = profile is "LiaraCrud" or "PortableCrud";
var publicOrigin = cloudCrud && !args.Contains("--check-model") ? CloudCrudSession.ValidateOrigin(builder.Configuration["Cloud:Origin"]) : null;
if (cloudCrud && !args.Contains("--check-model")) CloudCrudSession.ValidateSecrets(builder.Configuration["Cloud:PasswordHash"] ?? "", builder.Configuration["Banking:MasterKey"]);
var containerPortText = builder.Configuration["PORT"] ?? builder.Configuration["ASPNETCORE_HTTP_PORTS"] ?? "8080";
if (!int.TryParse(containerPortText, out var containerPort) || containerPort is < 1 or > 65535)
    throw new InvalidOperationException("PORT/ASPNETCORE_HTTP_PORTS must be a valid TCP port.");
builder.WebHost.ConfigureKestrel(o =>
{
    if (profile is "Liara" or "LiaraCrud" or "PortableCrud" or "LocalContainer") o.ListenAnyIP(containerPort);
    else o.Listen(IPAddress.Loopback, 5085);
    o.Limits.MaxRequestBodySize = 64 * 1024;
});
var configuredConnection = builder.Configuration.GetConnectionString("Organization");
if (cloudCrud && string.IsNullOrWhiteSpace(configuredConnection))
    configuredConnection = ReleaseConnection.BuildCloud(builder.Configuration);
var cs = ReleaseConnection.Validate(
    configuredConnection,
    profile,
    builder.Configuration["Deployment:DatabaseHost"],
    builder.Configuration["Deployment:DatabaseUser"]);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuditTrail>();
builder.Services.AddDbContext<OrganizationDbContext>((sp, o) => o.UseNpgsql(cs, p => p.MigrationsHistoryTable("__ef_migrations_history", "organization")).AddInterceptors(sp.GetRequiredService<AuditTrail>()));
builder.Services.AddDbContext<CatalogDbContext>((sp, o) => o.UseNpgsql(cs, p => p.MigrationsHistoryTable("__ef_migrations_history", "catalog")).AddInterceptors(sp.GetRequiredService<AuditTrail>()));
builder.Services.AddDbContext<Phase1DbContext>((sp, o) => o.UseNpgsql(cs, p => p.MigrationsHistoryTable("__ef_migrations_history", "phase1_data")).AddInterceptors(sp.GetRequiredService<AuditTrail>()));
if (cloudCrud) builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o => {
    o.Cookie.Name = cloudCrud ? "__Host-MehrYar.Crud" : profile == "Liara" ? "MehrYar.Session" : profile == "LocalContainer" ? "MehrYar.Crud.LocalSession" : "MehrYar.RC5.LocalSession";
    o.Cookie.HttpOnly = true;
    o.Cookie.Path = "/";
    o.Cookie.IsEssential = true;
    o.Cookie.SameSite = SameSiteMode.Strict;
    // HTTPS is terminated by trusted ingress; force Secure cookies in hosted mode.
    o.Cookie.SecurePolicy = profile is "Liara" or "LiaraCrud" or "PortableCrud" ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
    o.ExpireTimeSpan = TimeSpan.FromMinutes(30); o.SlidingExpiration = false;
    if (cloudCrud) o.Events.OnValidatePrincipal = async ctx => {
        var db = ctx.HttpContext.RequestServices.GetRequiredService<Phase1DbContext>();
        var configuredHash = builder.Configuration["Cloud:PasswordHash"]!;
        if (!await CloudCrudSession.IsValidAsync(db, ctx.Principal, configuredHash, ctx.HttpContext.RequestAborted)) {
            ctx.RejectPrincipal();
            await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    };
    o.Events.OnRedirectToLogin = ctx => { ctx.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = 403; return Task.CompletedTask; };
});
builder.Services.AddAuthorization(o => { o.DefaultPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder().RequireAuthenticatedUser().RequireRole("bootstrap-admin").Build(); o.FallbackPolicy = o.DefaultPolicy; });
builder.Services.AddRateLimiter(o => { o.RejectionStatusCode = 429; o.AddPolicy("login", _ => RateLimitPartition.GetFixedWindowLimiter("operator-login", _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 })); });
builder.Services.AddProblemDetails();
var app = builder.Build();
if (args.Contains("--migrate"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var orgDb = scope.ServiceProvider.GetRequiredService<OrganizationDbContext>();
    var catalogDb = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    var phase1Db = scope.ServiceProvider.GetRequiredService<Phase1DbContext>();
    ReleaseReadiness.RequireMigrationModels(orgDb, catalogDb, phase1Db);
    // Do not allow EF to provision a new database implicitly: compose must have created it.
    if (!await orgDb.Database.CanConnectAsync()) throw new InvalidOperationException("Provision the isolated target database before applying reviewed migrations.");
    // A session-level PostgreSQL lock spans all three independent migration histories.
    // Released automatically when the connection is disposed (including on failure).
    await using var migrationLock = new NpgsqlConnection(new NpgsqlConnectionStringBuilder(cs) { Pooling = false }.ConnectionString);
    await migrationLock.OpenAsync();
    await using (var lockCommand = new NpgsqlCommand("SELECT pg_try_advisory_lock(631925107)", migrationLock))
        if (await lockCommand.ExecuteScalarAsync() is not true) throw new InvalidOperationException("Another migration is running; retry after it completes.");
    foreach (var db in new DbContext[] { orgDb, catalogDb, phase1Db })
    {
        var known = db.Database.GetMigrations().ToHashSet(StringComparer.Ordinal);
        var applied = await db.Database.GetAppliedMigrationsAsync();
        if (applied.Any(m => !known.Contains(m))) throw new InvalidOperationException("Unknown migration history; refusing to alter the database.");
    }
    await orgDb.Database.MigrateAsync();
    await catalogDb.Database.MigrateAsync();
    await phase1Db.Database.MigrateAsync();
    await ReleaseReadiness.RequireReadyAsync(orgDb, catalogDb, phase1Db, CancellationToken.None);
    if (cloudCrud)
    {
        var verifier = Path.Combine(app.Environment.ContentRootPath, "verify-cloud-schema.sql");
        if (!File.Exists(verifier)) throw new InvalidOperationException("Cloud physical schema verifier missing.");
        await using var verifyConnection = new NpgsqlConnection(cs);
        await verifyConnection.OpenAsync();
        await using var verify = new NpgsqlCommand(await File.ReadAllTextAsync(verifier), verifyConnection) { CommandTimeout = 180 };
        await verify.ExecuteNonQueryAsync();
    }
    Console.WriteLine("Migrations applied and mapped columns verified; cloud schema integrity verified when enabled.");
    return;
}
if (args.Contains("--check-model"))
{
    await using var scope = app.Services.CreateAsyncScope();
    ReleaseReadiness.RequireMigrationModels(scope.ServiceProvider.GetRequiredService<OrganizationDbContext>(), scope.ServiceProvider.GetRequiredService<CatalogDbContext>(), scope.ServiceProvider.GetRequiredService<Phase1DbContext>());
    Console.WriteLine("RC5: all three migration snapshots match their models; 91 distinct mapped business/audit tables.");
    return;
}
var hash = cloudCrud ? builder.Configuration["Cloud:PasswordHash"] : builder.Configuration["Bootstrap:PasswordHash"];
if (string.IsNullOrWhiteSpace(hash)) throw new InvalidOperationException("An operator password hash is required.");

// No draft/simulation endpoints, OpenAPI exposure, or browser-controlled roles.
app.UseExceptionHandler();
app.Use(async (ctx, next) => {
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["Referrer-Policy"] = "no-referrer";
    if (profile is "Liara" or "LiaraCrud" or "PortableCrud") ctx.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
    ctx.Response.Headers["Content-Security-Policy"] = "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; connect-src 'self'; frame-ancestors 'none'; base-uri 'self'; form-action 'self'";
    ctx.Response.Headers["X-Frame-Options"] = "DENY";
    ctx.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    // Hosting ingress must terminate TLS and enforce HTTP-to-HTTPS. Never trust
    // a caller-supplied X-Forwarded-Proto header as evidence of TLS.
    if (cloudCrud && !ctx.Request.Path.StartsWithSegments("/health")) {
        if (!string.Equals(ctx.Request.Host.Value, publicOrigin!.Authority, StringComparison.OrdinalIgnoreCase)) { ctx.Response.StatusCode = 400; return; }
    }
    if (ctx.Request.Path.StartsWithSegments("/api")) {
        ctx.Response.Headers.CacheControl = "no-store";
        if (ctx.Request.Method is not ("GET" or "HEAD" or "OPTIONS")) {
            if (ctx.Request.Headers["X-MehrYar-Request"] != "1") { ctx.Response.StatusCode = 403; return; }
            if (cloudCrud && !string.Equals(ctx.Request.Headers["Origin"].ToString(), publicOrigin!.GetLeftPart(UriPartial.Authority), StringComparison.OrdinalIgnoreCase)) { ctx.Response.StatusCode = 403; return; }
        }
    }
    await next();
});
var dist = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "../../frontend/mehr-yar-web/dist"));
if (!File.Exists(Path.Combine(dist, "index.html"))) throw new InvalidOperationException("Build the frontend with npm ci and npm run build before startup.");
{
    var files = new PhysicalFileProvider(dist); app.Lifetime.ApplicationStopped.Register(files.Dispose);
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = files });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = files, OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.CacheControl = ctx.Context.Request.Path.StartsWithSegments("/assets")
            ? "public,max-age=31536000,immutable" : "no-cache";
    }});
}
app.UseAuthentication(); app.UseAuthorization(); app.UseRateLimiter();
app.MapPost("/api/v1/session/login", async (LoginRequest request, HttpContext ctx, Phase1DbContext db, CancellationToken ct) => {
    if (request.Password is null || request.Password.Length > 1024 || new PasswordHasher<string>().VerifyHashedPassword("bootstrap-admin", hash, request.Password) == PasswordVerificationResult.Failed) return Results.Unauthorized();
    var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier,"bootstrap-admin"), new Claim(ClaimTypes.Name,"bootstrap-admin"), new Claim(ClaimTypes.Role,"bootstrap-admin") }, CookieAuthenticationDefaults.AuthenticationScheme);
    if (cloudCrud) {
        ctx.User = new ClaimsPrincipal(identity);
        if (!await CloudCrudSession.CreateAsync(db, identity, hash, ct)) return Results.Forbid();
    }
    await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity)); return Results.Ok(new { actor = "bootstrap-admin" });
}).AllowAnonymous().RequireRateLimiting("login");
app.MapGet("/api/v1/session", () => Results.Ok(new { actor = "bootstrap-admin" }));
app.MapPost("/api/v1/session/logout", async (HttpContext ctx, Phase1DbContext db, CancellationToken ct) => {
    if (cloudCrud) await CloudCrudSession.RevokeAsync(db, ctx.User, ct);
    await ctx.SignOutAsync(); return Results.NoContent();
});
app.MapGet("/health/live", () => Results.Ok(new { status = "Healthy", edition = "CRUD" })).AllowAnonymous();
app.MapGet("/health/ready", async (OrganizationDbContext org, CatalogDbContext catalog, Phase1DbContext phase1, CancellationToken ct) => {
    try {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        await ReleaseReadiness.RequireReadyAsync(org, catalog, phase1, timeout.Token);
        return Results.Ok(new { status = "Ready", edition = "CRUD", tables = 91 });
    } catch (Exception) when (!ct.IsCancellationRequested) {
        return Results.Json(new { status = "NotReady", edition = "CRUD" }, statusCode: 503);
    }
}).AllowAnonymous();
// Fail closed before exposing the application if the database is not ready.
await using (var scope = app.Services.CreateAsyncScope())
{
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
    ReleaseReadiness.RequireMigrationModels(scope.ServiceProvider.GetRequiredService<OrganizationDbContext>(), scope.ServiceProvider.GetRequiredService<CatalogDbContext>(), scope.ServiceProvider.GetRequiredService<Phase1DbContext>());
    await ReleaseReadiness.RequireReadyAsync(scope.ServiceProvider.GetRequiredService<OrganizationDbContext>(), scope.ServiceProvider.GetRequiredService<CatalogDbContext>(), scope.ServiceProvider.GetRequiredService<Phase1DbContext>(), timeout.Token);
}
app.MapOrganizationEndpoints(); app.MapCatalogEndpoints(); app.MapPhase1Operations(); MehrYar.Api.Modules.Crud.CrudRegistry.Register(app); app.Run();
internal sealed record LoginRequest(string? Password);
