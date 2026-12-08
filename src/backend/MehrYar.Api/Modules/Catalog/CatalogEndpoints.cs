using MehrYar.Api.Modules.Organization.Endpoints;
using System.Text.Json;
using MehrYar.Api.Modules.Organization.Persistence;
using Microsoft.EntityFrameworkCore;
namespace MehrYar.Api.Modules.Catalog;

internal sealed record FieldRule(string Name, string Property, string Type, bool Required, string[] Options, string? When, string? WhenValue);
internal sealed record CatalogRequest(string? Section, JsonElement Data, Guid? Version);

internal static class CatalogEndpoints
{
    public static void MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        Map<EduGroups>(app, "edu_groups", new string[] {}, new FieldRule[] {
            new FieldRule("code", "Code", "text", true, new string[] {}, null, null),
            new FieldRule("name", "Name", "text", true, new string[] {}, null, null)
        });
        Map<Terms>(app, "terms", new string[] {}, new FieldRule[] {
            new FieldRule("tCenter", "TCenter", "guid", true, new string[] {}, null, null),
            new FieldRule("tYear", "TYear", "text", true, new string[] {}, null, null),
            new FieldRule("tSeason", "TSeason", "select", true, new string[] {"بهار", "تابستان", "پاییز", "زمستان"}, null, null),
            new FieldRule("tName", "TName", "text", true, new string[] {}, null, null),
            new FieldRule("tLock", "TLock", "select", false, new string[] {"باز", "قفل‌شده (ویرایش فقط با سوپرادمین)"}, null, null),
            new FieldRule("visible", "Visible", "checkbox", false, new string[] {}, null, null),
            new FieldRule("hidden", "Hidden", "checkbox", false, new string[] {}, null, null)
        });
        Map<EducationDefs>(app, "education_defs", new string[] {"مقطع تحصیلی", "رشته تحصیلی", "گرایش"}, new FieldRule[] {
            new FieldRule("name", "Name", "text", true, new string[] {}, null, null),
            new FieldRule("desc", "Desc", "text", false, new string[] {}, null, null)
        });
        Map<GradingPatterns>(app, "grading_patterns", new string[] {}, new FieldRule[] {
            new FieldRule("gpTitle", "GpTitle", "text", true, new string[] {}, null, null),
            new FieldRule("gpMax", "GpMax", "number", true, new string[] {}, null, null),
            new FieldRule("gpPass", "GpPass", "number", true, new string[] {}, null, null),
            new FieldRule("method", "Method", "select", true, new string[] {"فقط پایان‌ترم", "میانگین چند ورودی"}, null, null),
            new FieldRule("inputs", "Inputs", "textarea", true, new string[] {}, "method", "میانگین چند ورودی")
        });
        Map<JobDefs>(app, "job_defs", new string[] {"شغل", "وضعیت شغلی", "دستگاه محل اشتغال", "محل اشتغال"}, new FieldRule[] {
            new FieldRule("name", "Name", "text", true, new string[] {}, null, null),
            new FieldRule("desc", "Desc", "text", false, new string[] {}, null, null)
        });
        Map<AcquaintanceDefs>(app, "acquaintance_defs", new string[] {"نحوه آشنایی", "آشنایی با کامپیوتر"}, new FieldRule[] {
            new FieldRule("name", "Name", "text", true, new string[] {}, null, null)
        });
        Map<EmploymentInsurance>(app, "employment_insurance", new string[] {"نوع استخدام", "نوع قرارداد", "وضعیت کارمند", "رتبه علمی", "نحوه همکاری", "وضعیت بیمه", "سازمان بیمه"}, new FieldRule[] {
            new FieldRule("dictName", "DictName", "text", true, new string[] {}, null, null),
            new FieldRule("dictDesc", "DictDesc", "text", false, new string[] {}, null, null)
        });
        Map<CertificateTypes>(app, "certificate_types", new string[] {}, new FieldRule[] {
            new FieldRule("name", "Name", "text", true, new string[] {}, null, null),
            new FieldRule("code", "Code", "text", false, new string[] {}, null, null)
        });
        Map<ObjectionDefs>(app, "objection_defs", new string[] {"نوع اعتراض", "نتیجه اعتراض"}, new FieldRule[] {
            new FieldRule("name", "Name", "text", true, new string[] {}, null, null)
        });
        Map<BooksList>(app, "books_list", new string[] {}, new FieldRule[] {
            new FieldRule("code", "Code", "text", true, new string[] {}, null, null),
            new FieldRule("group", "Group", "guid", false, new string[] {}, null, null),
            new FieldRule("faName", "FaName", "text", true, new string[] {}, null, null),
            new FieldRule("enName", "EnName", "text", false, new string[] {}, null, null),
            new FieldRule("type", "Type", "select", false, new string[] {"تخصصی", "عمومی"}, null, null),
            new FieldRule("buyPrice", "BuyPrice", "number", true, new string[] {}, null, null),
            new FieldRule("sellPrice", "SellPrice", "number", true, new string[] {}, null, null)
        });
    }
    private static void Map<T>(IEndpointRouteBuilder app, string page, string[] tabs, FieldRule[] fields) where T : class, ICatalogRow, new()
    {
        var group = app.MapGroup($"/api/v1/catalog/{page}").RequireAuthorization().WithTags("Catalog");
        group.MapGet("", async (CatalogDbContext db, CancellationToken ct) =>
        {
            var rows = await db.Set<T>().AsNoTracking().OrderBy(x => EF.Property<DateTimeOffset>(x, "CreatedAtUtc")).Take(10001).ToListAsync(ct);
            if (rows.Count > 10000) return Results.Problem("Result exceeds local candidate limit; server paging required.", statusCode: 503);
            return Results.Ok(rows.Select(x => Shape(x, page, fields)));
        });
        group.MapPost("", (CatalogRequest req, CatalogDbContext db, OrganizationDbContext org, CancellationToken ct) => Save<T>(page, tabs, fields, null, req, db, org, ct));
        group.MapPut("/{id:guid}", (Guid id, CatalogRequest req, CatalogDbContext db, OrganizationDbContext org, CancellationToken ct) => Save<T>(page, tabs, fields, id, req, db, org, ct));
        group.MapPatch("/{id:guid}/archive", async (Guid id, Guid version, CatalogDbContext db, CancellationToken ct) =>
        {
            await OrganizationEndpoints.WriteGate.WaitAsync(ct);
            try {
            var row = await db.Set<T>().FindAsync(new object[] { id }, ct);
            if (row is null) return Results.NotFound();
            if (row.Version != version || row.IsArchived) return Results.Conflict(new { message = "رکورد تغییر کرده است؛ بازخوانی کنید." });
            if (row is Terms term && IsLocked(term)) return Results.Conflict(new { message = "ترم قفل است." });
            if (row is EduGroups edu && await db.Set<BooksList>().AnyAsync(b => b.Group == edu.Id && !b.IsArchived, ct)) return Results.Conflict(new { message = "گروه در فهرست کتاب فعال استفاده شده است." });
            row.IsArchived = true; row.Version = Guid.NewGuid(); row.UpdatedAtUtc = DateTimeOffset.UtcNow;
            return await Persist(db, ct) ?? Results.NoContent();
            } finally { OrganizationEndpoints.WriteGate.Release(); }
        });
    }
    private static bool IsLocked(Terms t) => t.TLock == "قفل‌شده (ویرایش فقط با سوپرادمین)";
    private static object Shape<T>(T row, string page, FieldRule[] fields) where T : ICatalogRow
    {
        var data = fields.ToDictionary(f => f.Name, f => typeof(T).GetProperty(f.Property)!.GetValue(row));
        if (row is Terms term) data["termCode"] = term.TermCode;
        return new { row.Id, PageId = page, row.Section, row.IsArchived, row.CreatedAtUtc, row.UpdatedAtUtc, row.Version, Data = data };
    }
    private static async Task<IResult> Save<T>(string page, string[] tabs, FieldRule[] fields, Guid? id, CatalogRequest req, CatalogDbContext db, OrganizationDbContext org, CancellationToken ct) where T : class, ICatalogRow, new()
    {
        await OrganizationEndpoints.WriteGate.WaitAsync(ct);
        try {
        var section = req.Section ?? "";
        if (tabs.Length == 0 ? section != "" : !tabs.Contains(section)) return Results.BadRequest(new { message = "زیرگروه نامعتبر است." });
        if (req.Data.ValueKind != JsonValueKind.Object) return Results.BadRequest();
        var errors = new Dictionary<string, string[]>();
        var seen = new HashSet<string>();
        foreach (var item in req.Data.EnumerateObject()) if (!seen.Add(item.Name) || !fields.Any(f => f.Name == item.Name)) errors[item.Name] = ["فیلد نامعتبر است."];
        var row = id is null ? new T { Section = section } : await db.Set<T>().FindAsync(new object[] { id.Value }, ct);
        if (row is null) return Results.NotFound();
        if (id is not null && (row.IsArchived || row.Section != section || row.Version != req.Version)) return Results.Conflict(new { message = "رکورد تغییر کرده یا بایگانی شده است؛ بازخوانی کنید." });
        if (row is Terms locked && IsLocked(locked)) return Results.Conflict(new { message = "ترم قفل است؛ بازگشایی هنوز مجاز نیست." });
        foreach (var f in fields)
        {
            var active = f.When is null || (req.Data.TryGetProperty(f.When, out var control) && control.ValueKind == JsonValueKind.String && control.GetString() == f.WhenValue);
            var present = req.Data.TryGetProperty(f.Name, out var val) && val.ValueKind != JsonValueKind.Null;
            object? parsed = null;
            if (!active && present) { errors[f.Name] = ["فیلد شرطی فعال نیست."]; continue; }
            if (active && present)
            {
                if (f.Type == "checkbox" && val.ValueKind is JsonValueKind.True or JsonValueKind.False) parsed = val.GetBoolean();
                else if (f.Type == "number" && val.ValueKind == JsonValueKind.Number && val.TryGetDecimal(out var n) && n >= 0 && n <= 9999999999999999m && decimal.Round(n, 2) == n) parsed = n;
                else if (f.Type == "guid" && val.ValueKind == JsonValueKind.String && Guid.TryParse(val.GetString(), out var key) && key != Guid.Empty) parsed = key;
                else if (f.Type is "text" or "textarea" or "select" && val.ValueKind == JsonValueKind.String)
                {
                    var str = val.GetString()!.Trim().Replace('ي', 'ی').Replace('ك', 'ک');
                    var limit = db.Model.FindEntityType(typeof(T))!.FindProperty(f.Property)!.GetMaxLength() ?? 1000;
                    if (str.Length > 0 && str.Length <= limit && str.Length <= 1000 && (f.Options.Length == 0 || f.Options.Contains(str))) parsed = str;
                }
                if (parsed is null) { errors[f.Name] = ["مقدار نامعتبر است."]; continue; }
            }
            if (active && f.Required && parsed is null) { errors[f.Name] = ["این فیلد الزامی است."]; continue; }
            if (f.Type == "checkbox" && parsed is null) parsed = false;
            typeof(T).GetProperty(f.Property)!.SetValue(row, parsed);
        }
        if (errors.Count != 0) return Results.ValidationProblem(errors);
        if (row is Terms term)
        {
            if (!await org.Centers.AnyAsync(x => x.Id == term.TCenter && x.IsActive, ct)) errors["tCenter"] = ["مرکز فعال انتخاب کنید."];
            if (term.Visible && term.Hidden) errors["visible"] = ["وضعیت نمایش متناقض است."];
            if (term.TYear.Length != 4 || !term.TYear.All(char.IsDigit)) errors["tYear"] = ["سال چهار رقمی وارد کنید."];
        }
        if (row is BooksList book && book.Group is Guid groupId && !await db.Set<EduGroups>().AnyAsync(x => x.Id == groupId && !x.IsArchived, ct)) errors["group"] = ["گروه فعال انتخاب کنید."];
        if (row is GradingPatterns grading && (grading.GpMax <= 0 || grading.GpPass > grading.GpMax || (grading.Method == "میانگین چند ورودی" && (grading.Inputs ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length is < 1 or > 10))) errors["grading"] = ["نمره و تعداد ورودی‌ها را بررسی کنید."];
        if (errors.Count != 0) return Results.ValidationProblem(errors);
        row.Version = Guid.NewGuid();
        if (id is null) db.Set<T>().Add(row); else row.UpdatedAtUtc = DateTimeOffset.UtcNow;
        return await Persist(db, ct) ?? Results.Ok(Shape(row, page, fields));
        } finally { OrganizationEndpoints.WriteGate.Release(); }
    }
    private static async Task<IResult?> Persist(CatalogDbContext db, CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); return null; }
        catch (DbUpdateConcurrencyException) { return Results.Conflict(new { message = "رکورد تغییر کرده است؛ بازخوانی کنید." }); }
        catch (DbUpdateException e) when (e.InnerException is Npgsql.PostgresException p && p.SqlState is "23505" or "23503" or "23514") { return Results.Conflict(new { message = "مقدار تکراری یا رابطه نامعتبر است." }); }
    }
}
