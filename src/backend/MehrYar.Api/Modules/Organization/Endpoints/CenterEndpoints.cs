using MehrYar.Api.Modules.Catalog;
using MehrYar.Api.Modules.Organization.Contracts;
using MehrYar.Api.Modules.Organization.Domain;
using MehrYar.Api.Modules.Organization.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MehrYar.Api.Modules.Organization.Endpoints;

internal static class CenterEndpoints
{
    internal static void MapCenterEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/centers").RequireAuthorization().WithTags("Organization");

        group.MapGet("", async (OrganizationDbContext db, CancellationToken ct) => Results.Ok(await db.Centers.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct)));

        group.MapGet("/{id:guid}", async (Guid id, OrganizationDbContext db, CancellationToken ct) =>
        {
            var record = await db.Centers.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
            return record is null ? Results.NotFound() : Results.Ok(record);
        });

        group.MapPost("", async (CenterRequest request, OrganizationDbContext db, CancellationToken ct) =>
        {
            var errors = Validate(request);
            if (errors.Count != 0) return Results.ValidationProblem(errors);
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try
            {
                if (!await db.Units.AnyAsync(x => x.Id == request.UnitId && x.IsActive, ct)) return Results.Conflict(new { message = "والد معتبر و فعال انتخاب کنید." });
                var record = new Center();
                record.UnitId = request.UnitId;
                Apply(record, request);
                db.Centers.Add(record);
                await db.SaveChangesAsync(ct);
                return Results.Created($"/api/v1/centers/{record.Id}", record);
            }
            finally { OrganizationEndpoints.WriteGate.Release(); }
        });

        group.MapPut("/{id:guid}", async (Guid id, string? version, CenterRequest request, OrganizationDbContext db, CancellationToken ct) =>
        {
            var errors = Validate(request);
            if (errors.Count != 0) return Results.ValidationProblem(errors);
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try
            {
                var record = await db.Centers.SingleOrDefaultAsync(x => x.Id == id, ct);
                if (record is null) return Results.NotFound();
                if (version != record.Version) return Results.Conflict(new { message = "رکورد تغییر کرده است؛ بازخوانی کنید." });
                if (!record.IsActive) return Results.Conflict(new { message = "رکورد غیرفعال است." });
                if (record.UnitId != request.UnitId) return Results.Conflict(new { message = "تغییر والد در نسخه نمایشی مجاز نیست." });
                Apply(record, request);
                record.UpdatedAtUtc = DateTimeOffset.UtcNow;
                await db.SaveChangesAsync(ct);
                return Results.Ok(record);
            }
            finally { OrganizationEndpoints.WriteGate.Release(); }
        });

        group.MapPatch("/{id:guid}/deactivate", async (Guid id, string? version, OrganizationDbContext db, CatalogDbContext catalog, CancellationToken ct) =>
        {
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try
            {
                var record = await db.Centers.SingleOrDefaultAsync(x => x.Id == id, ct);
                if (record is null) return Results.NotFound();
                if (version != record.Version) return Results.Conflict(new { message = "رکورد تغییر کرده است؛ بازخوانی کنید." });
                if (!record.IsActive) return Results.NoContent();
                if (await catalog.Set<Terms>().AnyAsync(x => x.TCenter == id && !x.IsArchived, ct)) return Results.Conflict(new { message = "ترم فعال وجود دارد." });
                if (await db.Buildings.AnyAsync(x => x.CenterId == id && x.IsActive, ct)) return Results.Conflict(new { message = "ابتدا زیرمجموعه‌های فعال را تعیین تکلیف کنید." });
                record.IsActive = false;
                record.UpdatedAtUtc = DateTimeOffset.UtcNow;
                await db.SaveChangesAsync(ct);
                return Results.NoContent();
            }
            finally { OrganizationEndpoints.WriteGate.Release(); }
        });
    }

    private static Dictionary<string, string[]> Validate(CenterRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (request.UnitId == Guid.Empty) errors["UnitId"] = ["والد الزامی است."];
        var name = InputValidation.Clean(request.Name, digits: false);
        InputValidation.Text(errors, "Name", name, true, 200);
        var managerName = InputValidation.Clean(request.ManagerName, digits: false);
        InputValidation.Text(errors, "ManagerName", managerName, true, 150);
        var managerPhone = InputValidation.Clean(request.ManagerPhone, digits: true);
        InputValidation.Text(errors, "ManagerPhone", managerPhone, true, 30);
        var phone = InputValidation.Clean(request.Phone, digits: true);
        InputValidation.Text(errors, "Phone", phone, true, 100);
        var fax = InputValidation.Clean(request.Fax, digits: true);
        InputValidation.Text(errors, "Fax", fax, false, 30);
        var email = InputValidation.Clean(request.Email, digits: false);
        InputValidation.Text(errors, "Email", email, false, 254);
        if (email is not null && !InputValidation.IsEmail(email)) errors["Email"] = ["قالب مقدار معتبر نیست."];
        var socialLinks = InputValidation.Clean(request.SocialLinks, digits: false);
        InputValidation.Text(errors, "SocialLinks", socialLinks, false, 1000);
        var address = InputValidation.Clean(request.Address, digits: false);
        InputValidation.Text(errors, "Address", address, false, 1000);
        return errors;
    }

    private static void Apply(Center record, CenterRequest request)
    {
        record.Name = InputValidation.Clean(request.Name, digits: false)!;
        record.ManagerName = InputValidation.Clean(request.ManagerName, digits: false)!;
        record.ManagerPhone = InputValidation.Clean(request.ManagerPhone, digits: true)!;
        record.Phone = InputValidation.Clean(request.Phone, digits: true)!;
        record.Fax = InputValidation.Clean(request.Fax, digits: true);
        record.Email = InputValidation.Clean(request.Email, digits: false);
        record.SocialLinks = InputValidation.Clean(request.SocialLinks, digits: false);
        record.Address = InputValidation.Clean(request.Address, digits: false);
    }
}
