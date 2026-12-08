using MehrYar.Api.Modules.Organization.Contracts;
using MehrYar.Api.Modules.Organization.Domain;
using MehrYar.Api.Modules.Organization.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MehrYar.Api.Modules.Organization.Endpoints;

internal static class ClassroomEndpoints
{
    internal static void MapClassroomEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/classrooms").RequireAuthorization().WithTags("Organization");

        group.MapGet("", async (OrganizationDbContext db, CancellationToken ct) => Results.Ok(await db.Classrooms.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct)));

        group.MapGet("/{id:guid}", async (Guid id, OrganizationDbContext db, CancellationToken ct) =>
        {
            var record = await db.Classrooms.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
            return record is null ? Results.NotFound() : Results.Ok(record);
        });

        group.MapPost("", async (ClassroomRequest request, OrganizationDbContext db, CancellationToken ct) =>
        {
            var errors = Validate(request);
            if (errors.Count != 0) return Results.ValidationProblem(errors);
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try
            {
                if (!await db.Buildings.AnyAsync(x => x.Id == request.BuildingId && x.IsActive, ct)) return Results.Conflict(new { message = "والد معتبر و فعال انتخاب کنید." });
                var record = new Classroom();
                record.BuildingId = request.BuildingId;
                Apply(record, request);
                db.Classrooms.Add(record);
                await db.SaveChangesAsync(ct);
                return Results.Created($"/api/v1/classrooms/{record.Id}", record);
            }
            finally { OrganizationEndpoints.WriteGate.Release(); }
        });
        group.MapPut("/{id:guid}", async (Guid id, string? version, ClassroomRequest request, OrganizationDbContext db, CancellationToken ct) =>
        {
            var errors = Validate(request);
            if (errors.Count != 0) return Results.ValidationProblem(errors);
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try {
                var row = await db.Classrooms.SingleOrDefaultAsync(x => x.Id == id, ct);
                if (row is null) return Results.NotFound();
                if (version != row.Version) return Results.Conflict(new { message = "رکورد تغییر کرده است؛ بازخوانی کنید." });
                if (!row.IsActive || row.BuildingId != request.BuildingId) return Results.Conflict(new { message = "رکورد غیرفعال است یا والد تغییر کرده است." });
                if (!await db.Buildings.AnyAsync(x => x.Id == row.BuildingId && x.IsActive, ct)) return Results.Conflict(new { message = "والد فعال نیست." });
                Apply(row, request); row.UpdatedAtUtc = DateTimeOffset.UtcNow;
                await db.SaveChangesAsync(ct); return Results.Ok(row);
            } finally { OrganizationEndpoints.WriteGate.Release(); }
        });
        group.MapPatch("/{id:guid}/deactivate", async (Guid id, string? version, OrganizationDbContext db, MehrYar.Api.Modules.Phase1Data.Phase1DbContext phase, CancellationToken ct) =>
        {
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try {
                var row = await db.Classrooms.SingleOrDefaultAsync(x => x.Id == id, ct);
                if (row is null) return Results.NotFound();
                if (version != row.Version) return Results.Conflict(new { message = "رکورد تغییر کرده است؛ بازخوانی کنید." });
                if (!row.IsActive) return Results.NoContent();
                if (await phase.Set<MehrYar.Api.Modules.Phase1Data.AcademicClassSessions>().AnyAsync(x => x.ClassroomId == id && x.Status == "scheduled", ct)) return Results.Conflict(new { message = "کلاس جلسه برنامه‌ریزی‌شده دارد." });
                row.IsActive = false; row.UpdatedAtUtc = DateTimeOffset.UtcNow;
                await db.SaveChangesAsync(ct); return Results.NoContent();
            } finally { OrganizationEndpoints.WriteGate.Release(); }
        });
    }

    private static Dictionary<string, string[]> Validate(ClassroomRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (request.BuildingId == Guid.Empty) errors["BuildingId"] = ["والد الزامی است."];
        var name = InputValidation.Clean(request.Name, digits: false);
        InputValidation.Text(errors, "Name", name, true, 200);
        var classroomType = InputValidation.Clean(request.ClassroomType, digits: false);
        InputValidation.Text(errors, "ClassroomType", classroomType, true, 30);
        if (classroomType is not ("Theory" or "Practical" or "Mixed" or "ComputerLab" or "Workshop" or "Laboratory")) errors["ClassroomType"] = ["گزینه معتبر انتخاب کنید."];
        InputValidation.Number(errors, "Floor", request.Floor, -30, 100);
        InputValidation.Number(errors, "Capacity", request.Capacity, 1, 10000);
        if (request.ExtraSeats is not null) InputValidation.Number(errors, "ExtraSeats", request.ExtraSeats, 0, 10000);
        var boardType = InputValidation.Clean(request.BoardType, digits: false);
        InputValidation.Text(errors, "BoardType", boardType, false, 80);
        var boardSize = InputValidation.Clean(request.BoardSize, digits: false);
        InputValidation.Text(errors, "BoardSize", boardSize, false, 100);
        var projector = InputValidation.Clean(request.Projector, digits: false);
        InputValidation.Text(errors, "Projector", projector, false, 100);
        var cooling = InputValidation.Clean(request.Cooling, digits: false);
        InputValidation.Text(errors, "Cooling", cooling, false, 80);
        var heating = InputValidation.Clean(request.Heating, digits: false);
        InputValidation.Text(errors, "Heating", heating, false, 80);
        if (request.TvCount is not null) InputValidation.Number(errors, "TvCount", request.TvCount, 0, 10000);
        if (request.TvInches is not null) InputValidation.Number(errors, "TvInches", request.TvInches, 0, 300);
        if (request.ComputerCount is not null) InputValidation.Number(errors, "ComputerCount", request.ComputerCount, 0, 10000);
        var computerSpecs = InputValidation.Clean(request.ComputerSpecs, digits: false);
        InputValidation.Text(errors, "ComputerSpecs", computerSpecs, false, 500);
        if (request.ConferenceCapacity is not null) InputValidation.Number(errors, "ConferenceCapacity", request.ConferenceCapacity, 0, 10000);
        var equipmentNotes = InputValidation.Clean(request.EquipmentNotes, digits: false);
        InputValidation.Text(errors, "EquipmentNotes", equipmentNotes, false, 1000);
        var availabilityNotes = InputValidation.Clean(request.AvailabilityNotes, digits: false);
        InputValidation.Text(errors, "AvailabilityNotes", availabilityNotes, false, 1000);
        return errors;
    }

    private static void Apply(Classroom record, ClassroomRequest request)
    {
        record.Name = InputValidation.Clean(request.Name, digits: false)!;
        record.ClassroomType = InputValidation.Clean(request.ClassroomType, digits: false)!;
        record.Floor = request.Floor.GetValueOrDefault();
        record.Capacity = request.Capacity.GetValueOrDefault();
        record.ExtraSeats = request.ExtraSeats;
        record.BoardType = InputValidation.Clean(request.BoardType, digits: false);
        record.BoardSize = InputValidation.Clean(request.BoardSize, digits: false);
        record.Projector = InputValidation.Clean(request.Projector, digits: false);
        record.Cooling = InputValidation.Clean(request.Cooling, digits: false);
        record.Heating = InputValidation.Clean(request.Heating, digits: false);
        record.TvCount = request.TvCount;
        record.TvInches = request.TvInches;
        record.ComputerCount = request.ComputerCount;
        record.ComputerSpecs = InputValidation.Clean(request.ComputerSpecs, digits: false);
        record.ConferenceCapacity = request.ConferenceCapacity;
        record.EquipmentNotes = InputValidation.Clean(request.EquipmentNotes, digits: false);
        record.AvailabilityNotes = InputValidation.Clean(request.AvailabilityNotes, digits: false);
    }
}
