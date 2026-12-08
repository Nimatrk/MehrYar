using MehrYar.Api.Modules.Organization.Contracts;
using MehrYar.Api.Modules.Organization.Domain;
using MehrYar.Api.Modules.Organization.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MehrYar.Api.Modules.Organization.Endpoints;

internal static class BuildingEndpoints
{
    internal static void MapBuildingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/buildings").RequireAuthorization().WithTags("Organization");

        group.MapGet("", async (OrganizationDbContext db, CancellationToken ct) => Results.Ok(await db.Buildings.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct)));

        group.MapGet("/{id:guid}", async (Guid id, OrganizationDbContext db, CancellationToken ct) =>
        {
            var record = await db.Buildings.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
            return record is null ? Results.NotFound() : Results.Ok(record);
        });

        group.MapPost("", async (BuildingRequest request, OrganizationDbContext db, CancellationToken ct) =>
        {
            var errors = Validate(request);
            if (errors.Count != 0) return Results.ValidationProblem(errors);
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try
            {
                if (!await db.Centers.AnyAsync(x => x.Id == request.CenterId && x.IsActive, ct)) return Results.Conflict(new { message = "والد معتبر و فعال انتخاب کنید." });
                var record = new Building();
                record.CenterId = request.CenterId;
                Apply(record, request);
                db.Buildings.Add(record);
                await db.SaveChangesAsync(ct);
                return Results.Created($"/api/v1/buildings/{record.Id}", record);
            }
            finally { OrganizationEndpoints.WriteGate.Release(); }
        });

        group.MapPut("/{id:guid}", async (Guid id, string? version, BuildingRequest request, OrganizationDbContext db, CancellationToken ct) =>
        {
            var errors = Validate(request);
            if (errors.Count != 0) return Results.ValidationProblem(errors);
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try
            {
                var record = await db.Buildings.SingleOrDefaultAsync(x => x.Id == id, ct);
                if (record is null) return Results.NotFound();
                if (version != record.Version) return Results.Conflict(new { message = "رکورد تغییر کرده است؛ بازخوانی کنید." });
                if (!record.IsActive) return Results.Conflict(new { message = "رکورد غیرفعال است." });
                if (record.CenterId != request.CenterId) return Results.Conflict(new { message = "تغییر والد در نسخه نمایشی مجاز نیست." });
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
                var record = await db.Buildings.SingleOrDefaultAsync(x => x.Id == id, ct);
                if (record is null) return Results.NotFound();
                if (version != record.Version) return Results.Conflict(new { message = "رکورد تغییر کرده است؛ بازخوانی کنید." });
                if (!record.IsActive) return Results.NoContent();
                if (await db.Classrooms.AnyAsync(x => x.BuildingId == id && x.IsActive, ct)) return Results.Conflict(new { message = "ابتدا زیرمجموعه‌های فعال را تعیین تکلیف کنید." });
                record.IsActive = false;
                record.UpdatedAtUtc = DateTimeOffset.UtcNow;
                await db.SaveChangesAsync(ct);
                return Results.NoContent();
            }
            finally { OrganizationEndpoints.WriteGate.Release(); }
        });
    }

    private static Dictionary<string, string[]> Validate(BuildingRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (request.CenterId == Guid.Empty) errors["CenterId"] = ["والد الزامی است."];
        var name = InputValidation.Clean(request.Name, digits: false);
        InputValidation.Text(errors, "Name", name, true, 200);
        var ownership = InputValidation.Clean(request.Ownership, digits: false);
        InputValidation.Text(errors, "Ownership", ownership, true, 30);
        if (ownership is not ("Owned" or "Leased" or "Provided")) errors["Ownership"] = ["گزینه معتبر انتخاب کنید."];
        var ownershipNotes = InputValidation.Clean(request.OwnershipNotes, digits: false);
        InputValidation.Text(errors, "OwnershipNotes", ownershipNotes, false, 500);
        var phone = InputValidation.Clean(request.Phone, digits: true);
        InputValidation.Text(errors, "Phone", phone, false, 30);
        var fax = InputValidation.Clean(request.Fax, digits: true);
        InputValidation.Text(errors, "Fax", fax, false, 30);
        var postalCode = InputValidation.Clean(request.PostalCode, digits: true);
        InputValidation.Text(errors, "PostalCode", postalCode, false, 10);
        if (postalCode is not null && !InputValidation.IsPostalCode(postalCode)) errors["PostalCode"] = ["قالب مقدار معتبر نیست."];
        var streetNumber = InputValidation.Clean(request.StreetNumber, digits: true);
        InputValidation.Text(errors, "StreetNumber", streetNumber, false, 30);
        var mapCoordinates = InputValidation.Clean(request.MapCoordinates, digits: false);
        InputValidation.Text(errors, "MapCoordinates", mapCoordinates, false, 100);
        var address = InputValidation.Clean(request.Address, digits: false);
        InputValidation.Text(errors, "Address", address, false, 1000);
        if (ownership == "Provided" && ownershipNotes is null) errors["OwnershipNotes"] = ["شرایط در اختیار بودن را توضیح دهید."];
        return errors;
    }

    private static void Apply(Building record, BuildingRequest request)
    {
        record.Name = InputValidation.Clean(request.Name, digits: false)!;
        record.Ownership = InputValidation.Clean(request.Ownership, digits: false)!;
        record.OwnershipNotes = InputValidation.Clean(request.OwnershipNotes, digits: false);
        record.Phone = InputValidation.Clean(request.Phone, digits: true);
        record.Fax = InputValidation.Clean(request.Fax, digits: true);
        record.PostalCode = InputValidation.Clean(request.PostalCode, digits: true);
        record.StreetNumber = InputValidation.Clean(request.StreetNumber, digits: true);
        record.MapCoordinates = InputValidation.Clean(request.MapCoordinates, digits: false);
        record.Address = InputValidation.Clean(request.Address, digits: false);
    }
}
