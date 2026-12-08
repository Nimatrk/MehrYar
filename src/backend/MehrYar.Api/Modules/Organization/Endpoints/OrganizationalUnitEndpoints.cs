using MehrYar.Api.Modules.Organization.Contracts;
using MehrYar.Api.Modules.Organization.Domain;
using MehrYar.Api.Modules.Organization.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MehrYar.Api.Modules.Organization.Endpoints;

internal static class OrganizationalUnitEndpoints
{
    internal static void MapOrganizationalUnitEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/organizational-units").RequireAuthorization().WithTags("Organization");

        group.MapGet("", async (OrganizationDbContext db, CancellationToken ct) => Results.Ok(await db.Units.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct)));

        group.MapGet("/{id:guid}", async (Guid id, OrganizationDbContext db, CancellationToken ct) =>
        {
            var record = await db.Units.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
            return record is null ? Results.NotFound() : Results.Ok(record);
        });

        group.MapPost("", async (OrganizationalUnitRequest request, OrganizationDbContext db, CancellationToken ct) =>
        {
            var errors = Validate(request);
            if (errors.Count != 0) return Results.ValidationProblem(errors);
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try
            {
                var record = new OrganizationalUnit();
                Apply(record, request);
                db.Units.Add(record);
                await db.SaveChangesAsync(ct);
                return Results.Created($"/api/v1/organizational-units/{record.Id}", record);
            }
            finally { OrganizationEndpoints.WriteGate.Release(); }
        });

        group.MapPut("/{id:guid}", async (Guid id, string? version, OrganizationalUnitRequest request, OrganizationDbContext db, CancellationToken ct) =>
        {
            var errors = Validate(request);
            if (errors.Count != 0) return Results.ValidationProblem(errors);
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try
            {
                var record = await db.Units.SingleOrDefaultAsync(x => x.Id == id, ct);
                if (record is null) return Results.NotFound();
                if (version != record.Version) return Results.Conflict(new { message = "رکورد تغییر کرده است؛ بازخوانی کنید." });
                if (!record.IsActive) return Results.Conflict(new { message = "رکورد غیرفعال است." });
                Apply(record, request);
                record.UpdatedAtUtc = DateTimeOffset.UtcNow;
                await db.SaveChangesAsync(ct);
                return Results.Ok(record);
            }
            finally { OrganizationEndpoints.WriteGate.Release(); }
        });

        group.MapPatch("/{id:guid}/deactivate", async (Guid id, string? version, OrganizationDbContext db, CancellationToken ct) =>
        {
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try
            {
                var record = await db.Units.SingleOrDefaultAsync(x => x.Id == id, ct);
                if (record is null) return Results.NotFound();
                if (version != record.Version) return Results.Conflict(new { message = "رکورد تغییر کرده است؛ بازخوانی کنید." });
                if (!record.IsActive) return Results.NoContent();
                if (await db.Centers.AnyAsync(x => x.UnitId == id && x.IsActive, ct)) return Results.Conflict(new { message = "ابتدا زیرمجموعه‌های فعال را تعیین تکلیف کنید." });
                record.IsActive = false;
                record.UpdatedAtUtc = DateTimeOffset.UtcNow;
                await db.SaveChangesAsync(ct);
                return Results.NoContent();
            }
            finally { OrganizationEndpoints.WriteGate.Release(); }
        });
    }

    private static Dictionary<string, string[]> Validate(OrganizationalUnitRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        var name = InputValidation.Clean(request.Name, digits: false);
        InputValidation.Text(errors, "Name", name, true, 200);
        var headName = InputValidation.Clean(request.HeadName, digits: false);
        InputValidation.Text(errors, "HeadName", headName, true, 150);
        var economicId = InputValidation.Clean(request.EconomicId, digits: true);
        InputValidation.Text(errors, "EconomicId", economicId, true, 32);
        var phone = InputValidation.Clean(request.Phone, digits: true);
        InputValidation.Text(errors, "Phone", phone, true, 30);
        var fax = InputValidation.Clean(request.Fax, digits: true);
        InputValidation.Text(errors, "Fax", fax, false, 30);
        var postalCode = InputValidation.Clean(request.PostalCode, digits: true);
        InputValidation.Text(errors, "PostalCode", postalCode, false, 10);
        if (postalCode is not null && !InputValidation.IsPostalCode(postalCode)) errors["PostalCode"] = ["قالب مقدار معتبر نیست."];
        var email = InputValidation.Clean(request.Email, digits: false);
        InputValidation.Text(errors, "Email", email, false, 254);
        if (email is not null && !InputValidation.IsEmail(email)) errors["Email"] = ["قالب مقدار معتبر نیست."];
        var website = InputValidation.Clean(request.Website, digits: false);
        InputValidation.Text(errors, "Website", website, false, 500);
        if (website is not null && !InputValidation.IsWebsite(website)) errors["Website"] = ["قالب مقدار معتبر نیست."];
        var socialLinks = InputValidation.Clean(request.SocialLinks, digits: false);
        InputValidation.Text(errors, "SocialLinks", socialLinks, false, 1000);
        var address = InputValidation.Clean(request.Address, digits: false);
        InputValidation.Text(errors, "Address", address, false, 1000);
        return errors;
    }

    private static void Apply(OrganizationalUnit record, OrganizationalUnitRequest request)
    {
        record.Name = InputValidation.Clean(request.Name, digits: false)!;
        record.HeadName = InputValidation.Clean(request.HeadName, digits: false)!;
        record.EconomicId = InputValidation.Clean(request.EconomicId, digits: true)!;
        record.Phone = InputValidation.Clean(request.Phone, digits: true)!;
        record.Fax = InputValidation.Clean(request.Fax, digits: true);
        record.PostalCode = InputValidation.Clean(request.PostalCode, digits: true);
        record.Email = InputValidation.Clean(request.Email, digits: false);
        record.Website = InputValidation.Clean(request.Website, digits: false);
        record.SocialLinks = InputValidation.Clean(request.SocialLinks, digits: false);
        record.Address = InputValidation.Clean(request.Address, digits: false);
    }
}
