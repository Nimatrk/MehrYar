using System.Data;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using MehrYar.Api.Modules.Phase1Data;
using MehrYar.Api.Modules.Organization.Endpoints;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MehrYar.Api.Modules.Crud;

internal sealed record CrudGuard(string Field, string Value);
internal sealed record CrudInput(Dictionary<string, JsonElement>? Values, string? Version);

// Explicit, typed registration only. No user-controlled table names, SQL or mass assignment.
// Local authenticated administrator, synthetic data only. Existing domain commands remain authoritative.
internal static class CrudEndpoints
{
    public static void Map<T, TDb>(IEndpointRouteBuilder app, string table, string[] readable, string[] writable,
        Dictionary<string, string> initial, CrudGuard? guard) where T : class, new() where TDb : DbContext
    {
        var props = readable.ToDictionary(n => n, n => typeof(T).GetProperty(n) ?? throw new InvalidOperationException($"Missing CRUD property: {typeof(T).Name}.{n}"));
        var write = writable.ToHashSet(StringComparer.Ordinal);
        var route = $"/api/v1/records/{table}";
        var group = app.MapGroup(route).RequireAuthorization();
        group.MapGet("", async (TDb db, int? offset, CancellationToken ct) =>
        {
            var start = offset ?? 0;
            if (start < 0 || start > 1000000) return Results.BadRequest(new { message = "شماره صفحه نامعتبر است." });
            var query = Visible(db.Set<T>().AsNoTracking(), db);
            var rows = await query.OrderBy(x => EF.Property<Guid>(x, "Id")).Skip(start).Take(51).ToListAsync(ct);
            var result = new List<object>();
            foreach(var row in rows.Take(50))
                result.Add(Shape(row,props,write.Count>0 && (db is not Phase1DbContext phase || await AllowedAsync(phase,row,false,ct)),guard));
            return Results.Ok(new { rows = result, hasMore = rows.Count > 50 });
        });
        group.MapGet("/{id:guid}", async (Guid id, TDb db, CancellationToken ct) =>
        {
            var entity = await Visible(db.Set<T>().AsNoTracking(), db).SingleOrDefaultAsync(x => EF.Property<Guid>(x, "Id") == id, ct);
            return entity is null ? Results.NotFound() : Results.Ok(Shape(entity, props, write.Count > 0 && (db is not Phase1DbContext phase || await AllowedAsync(phase,entity,false,ct)), guard));
        });
        if (write.Count == 0) return;
        group.MapPost("", (CrudInput input, TDb db, CancellationToken ct) => Mutate<T,TDb>(db, null, input, false, route, props, write, initial, guard, ct));
        group.MapPut("/{id:guid}", (Guid id, CrudInput input, TDb db, CancellationToken ct) => Mutate<T,TDb>(db, id, input, false, route, props, write, initial, guard, ct));
        // DELETE uses an explicit version query parameter rather than a request body.
        group.MapDelete("/{id:guid}", (Guid id, string version, TDb db, CancellationToken ct) => Mutate<T,TDb>(db, id, new CrudInput(null,version), true, route, props, write, initial, guard, ct));
    }

    private static IQueryable<T> Visible<T>(IQueryable<T> query, DbContext db) where T : class
    {
        // Never allow the special bootstrap principal or its person to be modified through record maintenance.
        if (db is Phase1DbContext phase && typeof(T) == typeof(PeoplePersons))
            return (IQueryable<T>)(object)((IQueryable<PeoplePersons>)(object)query).Where(p => !phase.Set<IdentityAccounts>().Any(a => a.PersonId == p.Id && a.Issuer == "mehryar-local-bootstrap"));
        if (db is Phase1DbContext && typeof(T) == typeof(IdentityAccounts))
            return (IQueryable<T>)(object)((IQueryable<IdentityAccounts>)(object)query).Where(a => a.Issuer != "mehryar-local-bootstrap");
        return query;
    }
    private static bool CanChange<T>(T row, CrudGuard? guard) => guard is null || (guard.Value == "@null" ? typeof(T).GetProperty(guard.Field)?.GetValue(row) is null : string.Equals(typeof(T).GetProperty(guard.Field)?.GetValue(row)?.ToString(), guard.Value, StringComparison.Ordinal));
    private static Dictionary<string, object?> Values<T>(T row, Dictionary<string,PropertyInfo> props) => props.ToDictionary(p => p.Key, p => p.Value.GetValue(row) is decimal d ? (object)d.ToString(CultureInfo.InvariantCulture) : p.Value.GetValue(row));
    private static string Version<T>(T row, Dictionary<string,PropertyInfo> props) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(Values(row,props))));
    private static object Shape<T>(T row, Dictionary<string,PropertyInfo> props, bool writable, CrudGuard? guard) => new { id = props["Id"].GetValue(row), version = Version(row,props), canEdit = writable && CanChange(row,guard), values = Values(row,props) };
    private static IResult Invalid(string message) => Results.BadRequest(new { message });
    private static IResult Conflict() => Results.Conflict(new { message = "رکورد تغییر کرده یا به رکورد دیگری وابسته است؛ داده‌ها را بازخوانی کنید." });

    private static async Task<IResult> Mutate<T,TDb>(TDb db, Guid? id, CrudInput input, bool delete, string route,
        Dictionary<string,PropertyInfo> props, HashSet<string> writable, Dictionary<string,string> initial, CrudGuard? guard, CancellationToken ct)
        where T : class,new() where TDb : DbContext
    {
        // Single transaction for the read/compare/write and audit interceptor. Serializable protects stale concurrent updates.
        await OrganizationEndpoints.WriteGate.WaitAsync(ct);
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            T? row = id is null ? new T() : await Visible(db.Set<T>(),db).SingleOrDefaultAsync(x => EF.Property<Guid>(x,"Id") == id.Value,ct);
            if (row is null) return Results.NotFound();
            if (id is not null && (!CanChange(row,guard) || !string.Equals(input.Version,Version(row,props),StringComparison.Ordinal))) return Conflict();
            if (db is Phase1DbContext phaseOld && id is not null && !await AllowedAsync(phaseOld,row,delete,ct)) return Conflict();
            // Parent identifiers cannot be reassigned on an existing row; delete/recreate an eligible record instead.
            var oldParents = id is null ? null : props.Where(x=> x.Key.EndsWith("Id",StringComparison.Ordinal) && x.Key != "Id").ToDictionary(x=>x.Key,x=>x.Value.GetValue(row));
            if (delete) db.Remove(row);
            else
            {
                if (input.Values is null || !writable.SetEquals(input.Values.Keys)) return Invalid("فیلدهای فرم نامعتبر یا ناقص است.");
                var entityType = db.Model.FindEntityType(typeof(T)) ?? throw new InvalidOperationException("Missing entity mapping.");
                foreach (var name in writable)
                {
                    var metadata = entityType.FindProperty(name) ?? throw new InvalidOperationException("Missing field mapping.");
                    var value = Parse(input.Values[name],props[name].PropertyType,metadata.IsNullable,metadata.GetMaxLength());
                    if (value is decimal number && metadata.GetScale() is int scale && decimal.Round(number, scale) != number)
                    {
                        return Invalid("تعداد رقم‌های اعشار بیش از حد مجاز است.");
                    }
                    props[name].SetValue(row,value);
                }
                if (id is null)
                {
                    foreach (var entry in initial)
                    {
                        var prop = typeof(T).GetProperty(entry.Key)!;
                        object? fixedValue = entry.Value switch {
                            "@null" => null,
                            "@guid" => prop.PropertyType == typeof(Guid) ? (object)Guid.NewGuid() : Guid.NewGuid().ToString("N"),
                            "@actor" => await LocalActorAsync((Phase1DbContext)(DbContext)db,ct),
                            _ => Parse(JsonSerializer.SerializeToElement(entry.Value),prop.PropertyType,false,null)
                        };
                        prop.SetValue(row,fixedValue);
                    }
                    db.Add(row);
                }
                if (oldParents is not null && oldParents.Any(x=>!Equals(x.Value,props[x.Key].GetValue(row)))) return Conflict();
                if (db is Phase1DbContext phaseNew && !await AllowedAsync(phaseNew,row,false,ct)) return Conflict();
                if (row is InventoryCenterStock stock) stock.Version = Guid.NewGuid();
            }
            // Keep aggregate totals in the same transaction when editing a target breakdown.
            if (db is Phase1DbContext phase && row is PlanningTargetBreakdowns breakdown)
            {
                var target = await phase.Set<PlanningCenterTargets>().SingleAsync(t=>t.Id==breakdown.TargetId,ct);
                var otherTotal = await phase.Set<PlanningTargetBreakdowns>().Where(x=>x.TargetId==target.Id && x.Id!=breakdown.Id).SumAsync(x=>x.TargetCount,ct);
                target.TargetTotal = checked(otherTotal + (delete ? 0 : breakdown.TargetCount));
            }
            await db.SaveChangesAsync(ct);
            // PostgreSQL normalizes timestamps and numeric scale. Version the persisted values.
            if (!delete)
            {
                await db.Entry(row).ReloadAsync(ct);
            }
            await tx.CommitAsync(ct);
            return delete ? Results.NoContent() : id is null ? Results.Created(route + "/" + props["Id"].GetValue(row),Shape(row,props,true,guard)) : Results.Ok(Shape(row,props,true,guard));
        }
        catch (FormatException) { return Invalid("نوع یا مقدار یکی از فیلدها نامعتبر است."); }
        catch (OverflowException) { return Invalid("عدد خارج از محدوده مجاز است."); }
        catch (DbUpdateException) { return Conflict(); }
        catch (PostgresException ex) when (ex.SqlState is "40001" or "40P01" or "23503" or "23505" or "23514" or "23502" or "22001" or "22003") { return Conflict(); }
        finally { OrganizationEndpoints.WriteGate.Release(); }
    }
    private static async Task<Guid> LocalActorAsync(Phase1DbContext db,CancellationToken ct)
    {
        var account = await db.Set<IdentityAccounts>().SingleOrDefaultAsync(a=>a.Issuer=="mehryar-local-bootstrap" && a.Subject=="bootstrap-admin",ct);
        if(account is null) { var person=new PeoplePersons {FullName="مدیر اولیه محلی",IsActive=true}; db.Add(person); account=new IdentityAccounts {PersonId=person.Id,Issuer="mehryar-local-bootstrap",Subject="bootstrap-admin",Status="active"}; db.Add(account); }
        if(account.Status!="active") throw new FormatException();
        return account.Id;
    }
    // Record maintenance never publishes forms, confirms financial events, edits a posted ledger or grants a login.
    private static async Task<bool> AllowedAsync<T>(Phase1DbContext db,T row,bool deleting,CancellationToken ct) where T:class
    {
        switch(row)
        {
            case IdentityAccounts a:
                return a.Issuer != "mehryar-local-bootstrap" && a.Status=="pending" && !await db.Set<IdentityAccounts>().AnyAsync(x=>x.PersonId==a.PersonId && x.Issuer=="mehryar-local-bootstrap",ct);
            case PeopleInstructorProfiles p:
                return !await db.Set<IdentityAccounts>().AnyAsync(x=>x.PersonId==p.PersonId && x.Issuer=="mehryar-local-bootstrap",ct);
            case PeopleLearnerProfiles p:
                return !await db.Set<IdentityAccounts>().AnyAsync(x=>x.PersonId==p.PersonId && x.Issuer=="mehryar-local-bootstrap",ct);
            case PeopleInstructorApplications p:
                return !await db.Set<IdentityAccounts>().AnyAsync(x=>x.PersonId==p.PersonId && x.Issuer=="mehryar-local-bootstrap",ct);
            case FinancePosTerminals p: return !p.IsActive;
            case FinanceGatewayConfigs p: return !p.IsActive;
            case IdentityScopeGrants p: return await db.Set<IdentityAccounts>().AnyAsync(a=>a.Id==p.AccountId && a.Issuer!="mehryar-local-bootstrap",ct);
            case PeopleLearnerRestrictions p: return await db.Set<PeopleRestrictionCategories>().AnyAsync(c=>c.Id==p.CategoryId && c.IsActive,ct);
            case AcademicInstructorAvailabilitySlots p:
                return deleting || !await db.Set<AcademicInstructorAvailabilitySlots>().AnyAsync(x=>x.Id!=p.Id && x.InstructorId==p.InstructorId && x.StartsAt<p.EndsAt && x.EndsAt>p.StartsAt,ct);
            case EvaluationInstructorEvaluationAssignments p:
                return await db.Set<EvaluationFormVersions>().AnyAsync(v=>v.Id==p.FormVersionId && v.Status=="published" && db.Set<EvaluationForms>().Any(f=>f.Id==v.FormId && f.FormType=="instructor" && f.IsActive),ct)
                    && await db.Set<AcademicCourseInstructors>().AnyAsync(x=>x.CourseId==p.CourseId && x.InstructorId==p.InstructorId,ct)
                    && !await db.Set<EvaluationInstructorEvaluationResponses>().AnyAsync(x=>x.AssignmentId==p.Id,ct);
            case EvaluationCourseSurveyAssignments p:
                return await db.Set<EvaluationFormVersions>().AnyAsync(v=>v.Id==p.FormVersionId && v.Status=="published" && db.Set<EvaluationForms>().Any(f=>f.Id==v.FormId && f.FormType=="learner" && f.IsActive),ct)
                    && !await db.Set<EvaluationSurveyResponses>().AnyAsync(x=>x.AssignmentId==p.Id,ct);
            case EvaluationSurveyResponses p:
                return await db.Set<AcademicEnrollments>().AnyAsync(x=>x.CourseId==p.CourseId && x.LearnerId==p.LearnerId && x.Status=="registered",ct);
            case EvaluationSurveyAnswers p:
                return await db.Set<EvaluationSurveyResponses>().AnyAsync(x=>x.Id==p.ResponseId && x.SubmittedAt==null,ct);
            case EvaluationInstructorEvaluationResponses p:
                return await db.Set<IdentityAccounts>().AnyAsync(x=>x.Id==p.EvaluatorId && x.Issuer!="mehryar-local-bootstrap",ct);
            case EvaluationInstructorEvaluationAnswers p:
                return await db.Set<EvaluationInstructorEvaluationResponses>().AnyAsync(x=>x.Id==p.ResponseId && x.SubmittedAt==null,ct);
            case PlanningTargetBreakdowns p:
                return await db.Set<PlanningCenterTargets>().AnyAsync(x=>x.Id==p.TargetId && x.Status=="draft",ct);
            case InventoryAmendments p: return p.ApprovedBy==null;

            case AcademicCourseInstructors p: return await db.Set<AcademicCourses>().AnyAsync(c=>c.Id==p.CourseId && c.Status=="draft",ct);
            case AcademicCalendarRules p: return await db.Set<AcademicCourses>().AnyAsync(c=>c.Id==p.CourseId && c.Status=="draft",ct);
            case AcademicCalendarRuleDays p: return await db.Set<AcademicCalendarRules>().AnyAsync(r=>r.Id==p.RuleId && db.Set<AcademicCourses>().Any(c=>c.Id==r.CourseId && c.Status=="draft"),ct);
            case EvaluationQuestions p: return await db.Set<EvaluationFormVersions>().AnyAsync(v=>v.Id==p.FormVersionId && v.Status=="draft",ct);
            case EvaluationAnswerOptions p: return await db.Set<EvaluationQuestions>().AnyAsync(q=>q.Id==p.QuestionId && db.Set<EvaluationFormVersions>().Any(v=>v.Id==q.FormVersionId && v.Status=="draft"),ct);
            case FinanceDiscountPolicyVersions p: return !await db.Set<FinanceDiscountAssignments>().AnyAsync(a=>a.VersionId==p.Id,ct);
            case FinanceDiscountLimits p: return !await db.Set<FinanceDiscountAssignments>().AnyAsync(a=>a.VersionId==p.VersionId,ct);
            case InventoryRequestLines p: return await db.Set<InventoryBookRequests>().AnyAsync(r=>r.Id==p.RequestId && r.Status=="draft",ct);
            case InventoryCenterStock p: return !deleting || (p.OnHand==0 && p.Reserved==0);
            default: return true;
        }
    }
    private static object? Parse(JsonElement value, Type type, bool nullable, int? maxLength)
    {
        var underlying = Nullable.GetUnderlyingType(type) ?? type;
        if (value.ValueKind == JsonValueKind.Null) { if (!nullable) throw new FormatException(); return null; }
        if (value.ValueKind != JsonValueKind.String && value.ValueKind != JsonValueKind.True && value.ValueKind != JsonValueKind.False && value.ValueKind != JsonValueKind.Number) throw new FormatException();
        var text = value.ValueKind == JsonValueKind.String ? value.GetString()! : value.GetRawText();
        if (string.IsNullOrWhiteSpace(text)) { if (!nullable) throw new FormatException(); return null; }
        if (underlying == typeof(string)) { text = text.Trim(); if (maxLength is int max && text.Length > max) throw new FormatException(); return text; }
        if (underlying == typeof(Guid)) { var guid = Guid.Parse(text); if (guid == Guid.Empty) throw new FormatException(); return guid; }
        if (underlying == typeof(bool)) return bool.Parse(text);
        if (underlying == typeof(int)) return int.Parse(text, NumberStyles.Integer,CultureInfo.InvariantCulture);
        if (underlying == typeof(long)) return long.Parse(text, NumberStyles.Integer,CultureInfo.InvariantCulture);
        if (underlying == typeof(decimal)) return decimal.Parse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture);
        if (underlying == typeof(DateOnly)) return DateOnly.ParseExact(text,"yyyy-MM-dd",CultureInfo.InvariantCulture);
        if (underlying == typeof(DateTimeOffset)) return DateTimeOffset.Parse(text,CultureInfo.InvariantCulture,DateTimeStyles.AssumeUniversal).ToUniversalTime();
        throw new FormatException();
    }
}
