using System.Data;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MehrYar.Api.Modules.Catalog;
using MehrYar.Api.Modules.Organization.Endpoints;
using MehrYar.Api.Modules.Organization.Persistence;
using Npgsql;

namespace MehrYar.Api.Modules.Phase1Data;

// Local authenticated administrator only. No external identity or payment claims.
internal static class Phase1Operations
{
    public static void MapPhase1Operations(this IEndpointRouteBuilder app)
    {
        var group=app.MapGroup("/api/v1/phase1").RequireAuthorization();
        group.MapGet("/pages/{page}", Read);
        group.MapGet("/lookups/{key}", Lookup);
        group.MapPost("/pages/{page}/{command}", Execute);
    }
    private sealed record ReadSection(string Name, object Rows);
    private sealed record Option(Guid Id, string Label);
    private static async Task<ReadSection> Section<T>(IQueryable<T> query,string name,CancellationToken ct)
    {
        var rows=await query.Take(10001).ToListAsync(ct);
        Need(rows.Count<=10000,"تعداد رکورد بیش از حد مجاز است؛ صفحه‌بندی لازم است.");
        return new(name,rows);
    }
    private static async Task<IResult> Read(string page, Phase1DbContext db, CatalogDbContext catalog, CancellationToken ct)
    {
        var sections=new List<ReadSection>();
        try {
        switch(page) {
case "bank_accounts":
 sections.Add(await Section(db.Set<FinanceBankAccounts>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.CenterId, x.BankName, x.Branch, x.AccountType, x.Usage, x.IsActive }), "finance.bank_accounts", ct));
 sections.Add(await Section(db.Set<FinancePosTerminals>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.BankAccountId, x.Provider, x.TerminalCode, x.IsActive }), "finance.pos_terminals", ct));
 sections.Add(await Section(db.Set<FinanceGatewayConfigs>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.BankAccountId, x.Provider, x.MerchantCode, x.IsActive }), "finance.gateway_configs", ct));
 break;
case "edu_calendar":
 sections.Add(await Section(db.Set<AcademicCourseDefinitions>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.Code, x.Title, x.EduGroupId, x.IsActive }), "academic.course_definitions", ct));
 sections.Add(await Section(db.Set<AcademicCourses>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.DefinitionId, x.TermId, x.Code, x.Capacity, x.Status }), "academic.courses", ct));
 sections.Add(await Section(db.Set<AcademicCourseInstructors>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.CourseId, x.InstructorId, x.Role }), "academic.course_instructors", ct));
 sections.Add(await Section(db.Set<AcademicClassSessions>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.CourseId, x.ClassroomId, x.InstructorId, x.StartsAt, x.EndsAt, x.Status }), "academic.class_sessions", ct));
 break;
case "instructors":
 sections.Add(await Section(db.Set<PeopleInstructorProfiles>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.PersonId, x.Major, x.University, x.EnglishLevel, x.Skills, x.Status }), "people.instructor_profiles", ct));
 sections.Add(await Section(db.Set<PeopleQualifications>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.InstructorId, x.Title, x.Issuer, x.IssuedOn }), "people.qualifications", ct));
 break;
case "applicant_approval":
 sections.Add(await Section(db.Set<PeopleInstructorApplications>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.PersonId, x.CenterId, x.SubmittedAt, x.Status, x.Note }), "people.instructor_applications", ct));
 sections.Add(await Section(db.Set<PeopleApplicationDecisions>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.ApplicationId, x.Decision, x.Note, x.CreatedAtUtc }), "people.application_decisions", ct));
 break;
case "placement_examiners":
 sections.Add(await Section(db.Set<PeopleExaminerAssignments>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.PersonId, x.CenterId, x.Specialty, x.ValidFrom, x.ValidUntil }), "people.examiner_assignments", ct));
 break;
case "instructor_availability":
 sections.Add(await Section(db.Set<AcademicInstructorAvailabilitySlots>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.InstructorId, x.CenterId, x.StartsAt, x.EndsAt, x.Status }), "academic.instructor_availability_slots", ct));
 break;
case "system_users":
 sections.Add(await Section(db.Set<IdentityAccounts>().AsNoTracking().Where(x=>x.Issuer!="mehryar-local-bootstrap").OrderBy(x=>x.Id).Select(x=>new { x.Id, x.PersonId, x.Issuer, x.Subject, x.Status, x.LastLoginAt }), "identity.accounts", ct));
 break;
case "learners":
 sections.Add(await Section(db.Set<PeoplePersons>().AsNoTracking().Where(x=>!db.Set<IdentityAccounts>().Any(a=>a.PersonId==x.Id && a.Issuer=="mehryar-local-bootstrap")).OrderBy(x=>x.Id).Select(x=>new {x.Id,x.FullName,x.IsActive}),"people.persons",ct));
 sections.Add(await Section(db.Set<PeopleLearnerProfiles>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.PersonId, x.EducationId, x.Status }), "people.learner_profiles", ct));
 sections.Add(await Section(db.Set<PeopleStudentProfiles>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.LearnerId, x.University, x.Major }), "people.student_profiles", ct));
 break;
case "account_control":
 sections.Add(await Section(db.Set<IdentityAccounts>().AsNoTracking().Where(x=>x.Issuer!="mehryar-local-bootstrap").OrderBy(x=>x.Id).Select(x=>new { x.Id, x.PersonId, x.Status, x.LastLoginAt, x.RevokedAt }), "identity.accounts", ct));
 sections.Add(await Section(db.Set<IdentityAccountStates>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.AccountId, x.PreviousStatus, x.NewStatus, x.Reason, x.CreatedAtUtc }), "identity.account_states", ct));
 break;
case "access_levels":
 sections.Add(await Section(db.Set<IdentityRoles>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.Code, x.Name, x.Description, x.IsActive }), "identity.roles", ct));
 sections.Add(await Section(db.Set<IdentityPermissions>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.Code, x.Description }), "identity.permissions", ct));
 sections.Add(await Section(db.Set<IdentityRolePermissions>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.RoleId, x.PermissionId }), "identity.role_permissions", ct));
 sections.Add(await Section(db.Set<IdentityScopeGrants>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.AccountId, x.RoleId, x.UnitId, x.CenterId, x.ValidFrom, x.ValidUntil, x.RevokedAt }), "identity.scope_grants", ct));
 break;
case "learner_restrictions":
 sections.Add(await Section(db.Set<PeopleRestrictionCategories>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.Code, x.Name, x.Description, x.IsActive }), "people.restriction_categories", ct));
 sections.Add(await Section(db.Set<PeopleLearnerRestrictions>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.LearnerId, x.CategoryId, x.Reason, x.Status, x.ValidFrom, x.ValidUntil }), "people.learner_restrictions", ct));
 break;
case "eval_forms":
 sections.Add(await Section(db.Set<EvaluationForms>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.Code, x.Name, x.FormType, x.IsActive }), "evaluation.forms", ct));
 sections.Add(await Section(db.Set<EvaluationFormVersions>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.FormId, x.VersionNumber, x.MaxScore, x.MinPass, x.Status, x.PublishedAt }), "evaluation.form_versions", ct));
 sections.Add(await Section(db.Set<EvaluationQuestions>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.FormVersionId, x.Position, x.Prompt, x.QuestionType, x.Weight, x.Required }), "evaluation.questions", ct));
 sections.Add(await Section(db.Set<EvaluationAnswerOptions>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.QuestionId, x.Position, x.Label, x.Score }), "evaluation.answer_options", ct));
 break;
case "instructor_eval_assign":
 sections.Add(await Section(db.Set<EvaluationInstructorEvaluationAssignments>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.FormVersionId, x.CourseId, x.InstructorId, x.OpensAt, x.ClosesAt }), "evaluation.instructor_evaluation_assignments", ct));
 break;
case "course_survey":
 sections.Add(await Section(db.Set<EvaluationCourseSurveyAssignments>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.FormVersionId, x.CourseId, x.OpensAt, x.ClosesAt }), "evaluation.course_survey_assignments", ct));
 break;
case "discount_types":
 sections.Add(await Section(db.Set<FinanceDiscountPolicies>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.Code, x.Name, x.IsActive }), "finance.discount_policies", ct));
 sections.Add(await Section(db.Set<FinanceDiscountPolicyVersions>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.PolicyId, x.VersionNumber, x.DiscountType, x.GeneralValue, x.SpecialValue, x.Currency, x.Stackable, x.StartsAt, x.EndsAt }), "finance.discount_policy_versions", ct));
 sections.Add(await Section(db.Set<FinanceDiscountLimits>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.VersionId, x.TotalUses, x.PerPersonUses }), "finance.discount_limits", ct));
 break;
case "discount_assign":
 sections.Add(await Section(db.Set<FinanceDiscountAssignments>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.VersionId, x.LearnerId, x.RevokedAt }), "finance.discount_assignments", ct));
 break;
case "course_reg_link":
 sections.Add(await Section(db.Set<AcademicRegistrationLinks>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.CourseId, x.Slug, x.ExpiresAt, x.PublishedAt, x.RevokedAt }), "academic.registration_links", ct));
 break;
case "term_schedule_link":
 sections.Add(await Section(db.Set<AcademicTermScheduleLinks>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.TermId, x.Slug, x.PublishedAt, x.RevokedAt }), "academic.term_schedule_links", ct));
 break;
case "center_vision":
 sections.Add(await Section(db.Set<PlanningCenterTargets>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.CenterId, x.Year, x.Name, x.TargetTotal, x.StudentGrowthPct, x.IncomeGrowthPct, x.Status }), "planning.center_targets", ct));
 sections.Add(await Section(db.Set<PlanningTargetBreakdowns>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.TargetId, x.EducationType, x.ContractType, x.DeliveryType, x.TargetCount }), "planning.target_breakdowns", ct));
 break;
case "book_allocation":
 sections.Add(await Section(db.Set<InventoryAllocations>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.CenterId, x.RequestId, x.AllocationDate, x.Status }), "inventory.allocations", ct));
 sections.Add(await Section(db.Set<InventoryAllocationLines>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.AllocationId, x.CenterId, x.BookId, x.Quantity }), "inventory.allocation_lines", ct));
 break;
case "book_sales":
 sections.Add(await Section(db.Set<InventorySales>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.CenterId, x.SaleNumber, x.Currency, x.Status, x.CompletedAt }), "inventory.sales", ct));
 sections.Add(await Section(db.Set<InventorySaleLines>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.SaleId, x.CenterId, x.BookId, x.Quantity, x.UnitPrice, x.DiscountAmount }), "inventory.sale_lines", ct));
 sections.Add(await Section(db.Set<FinancePaymentIntents>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.SaleId, x.Provider, x.Method, x.Currency, x.Amount, x.Status }), "finance.payment_intents", ct));
 break;
case "sales_management":
 sections.Add(await Section(db.Set<InventorySales>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.CenterId, x.SaleNumber, x.Currency, x.Status, x.CompletedAt }), "inventory.sales", ct));
 sections.Add(await Section(db.Set<InventoryAmendments>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.SaleId, x.Reason, x.Status, x.CreatedAtUtc }), "inventory.amendments", ct));
 break;
case "book_requests":
 sections.Add(await Section(db.Set<InventoryBookRequests>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.CenterId, x.Note, x.Status, x.CreatedAtUtc }), "inventory.book_requests", ct));
 sections.Add(await Section(db.Set<InventoryRequestLines>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.RequestId, x.BookId, x.Quantity }), "inventory.request_lines", ct));
 sections.Add(await Section(db.Set<InventoryApprovalDecisions>().AsNoTracking().OrderBy(x=>x.Id).Select(x=>new { x.Id, x.RequestId, x.Decision, x.Reason, x.CreatedAtUtc }), "inventory.approval_decisions", ct));
 break;
        case "sales_report": {
            var rows=await (from s in db.Set<InventorySales>().AsNoTracking()
                join l in db.Set<InventorySaleLines>().AsNoTracking() on s.Id equals l.SaleId
                where s.Status=="paid" || s.Status=="amended"
                select new { s.CenterId,s.SaleNumber,s.Currency,s.CompletedAt,s.Status,l.BookId,l.Quantity,l.UnitPrice,l.DiscountAmount,Net=l.UnitPrice*l.Quantity-l.DiscountAmount }).Take(10001).ToListAsync(ct);
            Need(rows.Count<=10000,"حجم گزارش بیش از حد مجاز است.");
            // Accounting reconciliation is separate; show payment status rather than inventing payment confirmation.
            sections.Add(new("inventory.sale_lines",rows));
            sections.Add(await Section(db.Set<FinancePaymentIntents>().AsNoTracking().Where(x=>x.Status=="confirmed").OrderBy(x=>x.Id).Select(x=>new {x.Id,x.SaleId,x.Currency,x.Amount,x.Status}),"finance.payment_intents",ct)); break;
        }
        case "inventory_report": {
            var stock=await db.Set<InventoryCenterStock>().AsNoTracking().OrderBy(x=>x.CenterId).Take(10001).ToListAsync(ct);
            Need(stock.Count<=10000,"حجم گزارش بیش از حد مجاز است.");
            var ids=stock.Select(x=>x.BookId).Distinct().ToArray();
            var books=await catalog.Set<BooksList>().AsNoTracking().Where(x=>ids.Contains(x.Id)).ToDictionaryAsync(x=>x.Id,ct);
            var sold=await (from l in db.Set<InventorySaleLines>().AsNoTracking() join s in db.Set<InventorySales>().AsNoTracking() on l.SaleId equals s.Id where s.Status=="paid" group l by l.StockId into g select new {Id=g.Key,Qty=g.Sum(x=>(long)x.Quantity)}).ToDictionaryAsync(x=>x.Id,x=>x.Qty,ct);
            sections.Add(new("inventory.center_stock", stock.Select(x=>new { x.CenterId,x.BookId,BookName=books.GetValueOrDefault(x.BookId)?.FaName,x.OnHand,x.Reserved,Available=x.OnHand-x.Reserved,Sold=sold.GetValueOrDefault(x.Id),x.ReorderLevel,LowStock=x.OnHand-x.Reserved<=x.ReorderLevel,PurchaseValue=books.GetValueOrDefault(x.BookId)?.BuyPrice*x.OnHand,SaleValue=books.GetValueOrDefault(x.BookId)?.SellPrice*x.OnHand }).ToArray())); break;
        }
        default: return Results.NotFound();
        }
        return Results.Ok(sections);
        } catch (DomainFailure e) {return Results.Conflict(new {message=e.Message});}
    }
    private static async Task<IResult> Lookup(string key, Phase1DbContext db, OrganizationDbContext org, CatalogDbContext catalog,CancellationToken ct)
    {
        IQueryable<Option>? query=key switch {
"bank_accounts" => db.Set<FinanceBankAccounts>().Select(x=>new Option(x.Id,(x.BankName??"بانک")+" / "+x.Id.ToString())),
"centers" => org.Centers.Where(x=>x.IsActive).Select(x=>new Option(x.Id,x.Name)),
"classrooms" => org.Classrooms.Where(x=>x.IsActive).Select(x=>new Option(x.Id,x.Name)),
"books" => catalog.Set<BooksList>().Where(x=>!x.IsArchived).Select(x=>new Option(x.Id,x.Code+" / "+x.FaName)),
"groups" => catalog.Set<EduGroups>().Where(x=>!x.IsArchived).Select(x=>new Option(x.Id,x.Name)),
"terms" => catalog.Set<Terms>().Where(x=>!x.IsArchived).Select(x=>new Option(x.Id,x.TName)),
"persons" => db.Set<PeoplePersons>().Where(x=>x.IsActive && !db.Set<IdentityAccounts>().Any(a=>a.PersonId==x.Id && a.Issuer=="mehryar-local-bootstrap")).Select(x=>new Option(x.Id,x.FullName)),
"applications" => db.Set<PeopleInstructorApplications>().Where(x=>x.Status=="pending").Select(x=>new Option(x.Id,x.Id.ToString())),
"accounts" => db.Set<IdentityAccounts>().Where(x=>x.Issuer!="mehryar-local-bootstrap").Select(x=>new Option(x.Id,x.Subject)),
"restriction_categories" => db.Set<PeopleRestrictionCategories>().Where(x=>x.IsActive).Select(x=>new Option(x.Id,x.Name)),
"definitions" => db.Set<AcademicCourseDefinitions>().Where(x=>x.IsActive).Select(x=>new Option(x.Id,x.Title)),
"courses" => db.Set<AcademicCourses>().Where(x=>x.Status!="cancelled").Select(x=>new Option(x.Id,x.Code)),
"forms" => db.Set<EvaluationForms>().Where(x=>x.IsActive).Select(x=>new Option(x.Id,x.Name)),
"form_versions" => db.Set<EvaluationFormVersions>().Select(x=>new Option(x.Id,x.Id.ToString()+" / "+x.Status)),
"discount_versions" => db.Set<FinanceDiscountPolicyVersions>().Select(x=>new Option(x.Id,x.Id.ToString())),
"discount_assignments" => db.Set<FinanceDiscountAssignments>().Where(x=>x.RevokedAt==null).Select(x=>new Option(x.Id,x.Id.ToString())),
"requests" => db.Set<InventoryBookRequests>().Where(x=>x.Status=="approved"||x.Status=="submitted").Select(x=>new Option(x.Id,x.Id.ToString()+" / "+x.Status)),
"sales" => db.Set<InventorySales>().Where(x=>x.Status=="pending").Select(x=>new Option(x.Id,x.SaleNumber)),
        "instructors" => from i in db.Set<PeopleInstructorProfiles>() join p in db.Set<PeoplePersons>() on i.PersonId equals p.Id where p.IsActive && i.Status!="inactive" select new Option(i.Id,p.FullName),
        "learners" => from i in db.Set<PeopleLearnerProfiles>() join p in db.Set<PeoplePersons>() on i.PersonId equals p.Id where p.IsActive && i.Status!="inactive" select new Option(i.Id,p.FullName),
        _ => null };
        if(query is null) return Results.NotFound();
        var rows=await query.Take(10001).ToListAsync(ct);
        if(rows.Count>10000) return Results.Conflict(new {message="تعداد گزینه‌ها بیش از حد مجاز است."});
        return Results.Ok(rows.OrderBy(x=>x.Label).ThenBy(x=>x.Id));
    }
    private static async Task<IResult> Execute(string page,string command,JsonElement input,Phase1DbContext db,OrganizationDbContext org,CatalogDbContext catalog,HttpContext http,IConfiguration config,CancellationToken ct)
    {
        if(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!="bootstrap-admin") return Results.Forbid();
        await OrganizationEndpoints.WriteGate.WaitAsync(ct);
        try {
            var a=new Arguments(input);
            await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,ct);
            // This is the persisted representation of the already authenticated local operator, not an external account or fabricated reviewer.
            var local=await db.Set<IdentityAccounts>().SingleOrDefaultAsync(x=>x.Issuer=="mehryar-local-bootstrap" && x.Subject=="bootstrap-admin",ct);
            if(local==null){var person=new PeoplePersons {FullName="مدیر اولیه محلی",IsActive=true}; db.Add(person);local=new IdentityAccounts {PersonId=person.Id,Issuer="mehryar-local-bootstrap",Subject="bootstrap-admin",Status="active"};db.Add(local);}
            Need(local.Status=="active","حساب محلی فعال نیست.");
            var actor=local.Id;
            // Identical operation keys cannot be used to replay a successful command.
            var key=a.Operation.ToString("N");
            var scope=page+"/"+command;
            Need(!await db.Set<IntegrationIdempotencyRecords>().AnyAsync(x=>x.Scope==scope && x.RequestKey==key,ct),"این عملیات قبلاً ثبت شده است؛ بازخوانی کنید.");
            switch(scope) {
case "eval_forms/version": { var f=await Find<EvaluationForms>(db,a.Guid("form"),ct);Need(f.IsActive,"فرم غیرفعال است.");var versions=await db.Set<EvaluationFormVersions>().Where(x=>x.FormId==f.Id).ToListAsync(ct);Need(!versions.Any(x=>x.Status=="draft"),"نسخه پیش‌نویس باز موجود است.");var max=a.Decimal("max",0.0001m,100000m);db.Add(new EvaluationFormVersions{FormId=f.Id,VersionNumber=versions.Count==0?1:checked(versions.Max(x=>x.VersionNumber)+1),MaxScore=max,MinPass=a.Decimal("pass",0,max),Status="draft"}); break; }
case "instructors/person": { db.Add(new PeoplePersons { FullName=a.Text("name",200),IsActive=true }); break; }
            case "bank_accounts/register": {
                var center=a.Guid("center");await Center(org,center,ct);
                var iban=a.Text("iban",34).Replace(" ","").ToUpperInvariant();
                Need(iban.Length==26 && iban.StartsWith("IR",StringComparison.Ordinal) && iban.Skip(2).All(c=>c>='0'&&c<='9'),"ساختار شماره شبا نامعتبر است.");
                var numeric=iban[4..]+"1827"+iban.Substring(2,2); int remainder=0;foreach(var digit in numeric)remainder=(remainder*10+digit-'0')%97;Need(remainder==1,"رقم کنترل شبا نامعتبر است.");
                var configured=config["Banking:MasterKey"];byte[] master=Array.Empty<byte>();
                try{if(configured!=null)master=Convert.FromBase64String(configured);}catch(FormatException){}
                Need(master.Length==32,"کلید رمزنگاری بانک پیکربندی نشده است؛ عملیات مسدود است.");
                byte[] enc=System.Security.Cryptography.HMACSHA256.HashData(master,System.Text.Encoding.UTF8.GetBytes("MehrYar/bank/encryption/v1"));
                byte[] mac=System.Security.Cryptography.HMACSHA256.HashData(master,System.Text.Encoding.UTF8.GetBytes("MehrYar/bank/digest/v1"));
                try{
                    var plain=System.Text.Encoding.UTF8.GetBytes(iban);var nonce=System.Security.Cryptography.RandomNumberGenerator.GetBytes(12);var cipher=new byte[plain.Length];var tag=new byte[16];
                    using(var aes=new System.Security.Cryptography.AesGcm(enc,16))aes.Encrypt(nonce,plain,cipher,tag,center.ToByteArray());
                    var digest=System.Security.Cryptography.HMACSHA256.HashData(mac,plain);
                    System.Security.Cryptography.CryptographicOperations.ZeroMemory(plain);
                    db.Add(new FinanceBankAccounts {CenterId=center,AccountType=a.Text("type",50),Usage=a.Choice("usage","pos","gateway","both"),BankName=a.Text("bank",150),Branch=a.Text("branch",150),IbanCiphertext=new byte[]{1}.Concat(nonce).Concat(tag).Concat(cipher).ToArray(),IbanDigest=digest,IsActive=false});
                } finally {System.Security.Cryptography.CryptographicOperations.ZeroMemory(master);System.Security.Cryptography.CryptographicOperations.ZeroMemory(enc);System.Security.Cryptography.CryptographicOperations.ZeroMemory(mac);}
                break;
            }
            case "bank_accounts/terminal": {
                var account=await Find<FinanceBankAccounts>(db,a.Guid("account"),ct); db.Add(new FinancePosTerminals { BankAccountId=account.Id,Provider=a.Text("provider",80),TerminalCode=a.Text("code",100),IsActive=false });break;
            }

case "instructors/create": { var person = a.Guid("person"); await Person(db,person,ct); Need(!await db.Set<PeopleInstructorProfiles>().AnyAsync(x=>x.PersonId==person,ct),"پرونده مدرس موجود است."); db.Add(new PeopleInstructorProfiles { PersonId=person, Major=a.Text("major",200), University=a.Text("university",200), Skills=a.Text("skills",2000), Status="pending" }); break; }
case "instructors/qualification": { var instructor=a.Guid("instructor"); await Find<PeopleInstructorProfiles>(db,instructor,ct); db.Add(new PeopleQualifications { InstructorId=instructor, Title=a.Text("title",200), Issuer=a.Text("issuer",200), IssuedOn=a.Date("issued") }); break; }
case "learners/person": { db.Add(new PeoplePersons { FullName=a.Text("name",200), IsActive=true }); break; }
case "learners/create": { var person=a.Guid("person"); await Person(db,person,ct); Need(!await db.Set<PeopleLearnerProfiles>().AnyAsync(x=>x.PersonId==person,ct),"پرونده فراگیر موجود است."); db.Add(new PeopleLearnerProfiles { PersonId=person, Status="pending" }); break; }
case "learners/student": { var learner=a.Guid("learner"); await Find<PeopleLearnerProfiles>(db,learner,ct); db.Add(new PeopleStudentProfiles { LearnerId=learner, University=a.Text("university",200), Major=a.Text("major",200) }); break; }
case "applicant_approval/submit": { var person=a.Guid("person"); var center=a.Guid("center"); await Person(db,person,ct); await Center(org,center,ct); Need(!await db.Set<PeopleInstructorApplications>().AnyAsync(x=>x.PersonId==person && x.Status=="pending",ct),"درخواست باز موجود است."); db.Add(new PeopleInstructorApplications { PersonId=person,CenterId=center,SubmittedAt=DateTimeOffset.UtcNow,Status="pending",Note=a.Text("note",2000) }); break; }
case "applicant_approval/decide": { var row=await Find<PeopleInstructorApplications>(db,a.Guid("application"),ct); Need(row.Status=="pending","درخواست قبلاً بررسی شده است."); var decision=a.Choice("decision","approved","rejected"); row.Status=decision; db.Add(new PeopleApplicationDecisions { ApplicationId=row.Id,ReviewerId=actor,Decision=decision,Note=a.Text("note",2000) }); if(decision=="approved") { await Person(db,row.PersonId,ct); Need(!await db.Set<PeopleInstructorProfiles>().AnyAsync(x=>x.PersonId==row.PersonId,ct),"پرونده مدرس موجود است."); var profile=new PeopleInstructorProfiles { PersonId=row.PersonId, Status="pending" }; db.Add(profile); db.Add(new PeopleConversionEvents { ApplicationId=row.Id, InstructorId=profile.Id, ActorId=actor }); } break; }
case "placement_examiners/assign": { var person=a.Guid("person"); var center=a.Guid("center"); await Person(db,person,ct); await Center(org,center,ct); var from=a.Date("from"); var until=a.Date("until"); Need(until>=from,"تاریخ پایان نامعتبر است."); db.Add(new PeopleExaminerAssignments { PersonId=person,CenterId=center,Specialty=a.Text("specialty",200),ValidFrom=from,ValidUntil=until }); break; }
case "instructor_availability/create": { var instructor=a.Guid("instructor"); var center=a.Guid("center"); await Find<PeopleInstructorProfiles>(db,instructor,ct); await Center(org,center,ct); var start=a.Time("start"); var end=a.Time("end"); Need(end>start,"زمان پایان نامعتبر است."); Need(!await db.Set<AcademicInstructorAvailabilitySlots>().AnyAsync(x=>x.InstructorId==instructor && x.StartsAt<end && x.EndsAt>start,ct),"بازه همپوشان است."); db.Add(new AcademicInstructorAvailabilitySlots { InstructorId=instructor,CenterId=center,StartsAt=start,EndsAt=end,Status="pending" }); break; }
case "system_users/pending": { var person=a.Guid("person"); await Person(db,person,ct); var issuer=a.Text("issuer",300); Need(issuer!="mehryar-local-bootstrap","صادرکننده رزروشده است."); db.Add(new IdentityAccounts { PersonId=person,Issuer=issuer,Subject=a.Text("subject",300),Status="pending" }); break; }
case "account_control/suspend": { var account=await Find<IdentityAccounts>(db,a.Guid("account"),ct); Need(account.Issuer!="mehryar-local-bootstrap" && account.Status=="active","فقط حساب خارجی فعال قابل تعلیق است."); var previous=account.Status; account.Status="suspended"; account.RevokedAt=DateTimeOffset.UtcNow; foreach(var session in await db.Set<IdentitySessions>().Where(x=>x.AccountId==account.Id && x.RevokedAt==null).ToListAsync(ct)) session.RevokedAt=DateTimeOffset.UtcNow; db.Add(new IdentityAccountStates { AccountId=account.Id,ActorId=actor,PreviousStatus=previous,NewStatus="suspended",Reason=a.Text("reason",1000) }); break; }
case "access_levels/role": { db.Add(new IdentityRoles { Code=a.Text("code",80), Name=a.Text("name",150),Description=a.Text("description",1000),IsActive=false }); break; }
case "learner_restrictions/category": { db.Add(new PeopleRestrictionCategories { Code=a.Text("code",80),Name=a.Text("name",200),IsActive=true }); break; }
case "learner_restrictions/request": { var learner=a.Guid("learner"); await Find<PeopleLearnerProfiles>(db,learner,ct); var category=await Find<PeopleRestrictionCategories>(db,a.Guid("category"),ct); Need(category.IsActive,"دسته غیرفعال است."); var start=a.Time("start"); var end=a.Time("end"); Need(end>start,"بازه نامعتبر است."); db.Add(new PeopleLearnerRestrictions { LearnerId=learner,CategoryId=category.Id,RequestedBy=actor,Reason=a.Text("reason",2000),Status="pending",ValidFrom=start,ValidUntil=end }); break; }
case "edu_calendar/definition": { var group=a.Guid("group"); Need(await catalog.Set<EduGroups>().AnyAsync(x=>x.Id==group && !x.IsArchived,ct),"گروه فعال نیست."); db.Add(new AcademicCourseDefinitions { EduGroupId=group,Code=a.Text("code",80),Title=a.Text("title",200),IsActive=true }); break; }
case "edu_calendar/course": { var definition=await Find<AcademicCourseDefinitions>(db,a.Guid("definition"),ct); Need(definition.IsActive,"درس غیرفعال است."); var term=a.Guid("term"); await Term(catalog,term,ct); db.Add(new AcademicCourses { DefinitionId=definition.Id,TermId=term,Code=a.Text("code",80),Capacity=a.Int("capacity",1,10000),Status="draft" }); break; }
case "edu_calendar/assign": { var course=await Find<AcademicCourses>(db,a.Guid("course"),ct); Need(course.Status=="draft","فقط درس پیش‌نویس قابل تغییر است."); var instructor=await Find<PeopleInstructorProfiles>(db,a.Guid("instructor"),ct); Need(instructor.Status!="inactive","مدرس غیرفعال است."); db.Add(new AcademicCourseInstructors { CourseId=course.Id,InstructorId=instructor.Id,Role="primary" }); break; }
case "edu_calendar/session": { var course=await Find<AcademicCourses>(db,a.Guid("course"),ct); Need(course.Status=="draft","درس قابل زمان‌بندی نیست."); var term=await Term(catalog,course.TermId,ct); var instructor=a.Guid("instructor"); var room=a.Guid("classroom"); Need(await db.Set<AcademicCourseInstructors>().AnyAsync(x=>x.CourseId==course.Id && x.InstructorId==instructor,ct),"مدرس به درس تخصیص ندارد."); Need(await (from r in org.Classrooms join b in org.Buildings on r.BuildingId equals b.Id where r.Id==room && r.IsActive && b.IsActive && b.CenterId==term.TCenter && r.Capacity>=course.Capacity select r.Id).AnyAsync(ct),"کلاس نامعتبر یا ظرفیت ناکافی است."); var start=a.Time("start"); var end=a.Time("end"); Need(end>start,"زمان پایان نامعتبر است."); Need(!await db.Set<AcademicClassSessions>().AnyAsync(x=>x.Status!="cancelled" && (x.ClassroomId==room || x.InstructorId==instructor || x.CourseId==course.Id) && x.StartsAt<end && x.EndsAt>start,ct),"تعارض زمانی وجود دارد."); db.Add(new AcademicClassSessions { CourseId=course.Id,InstructorId=instructor,ClassroomId=room,StartsAt=start,EndsAt=end,Status="scheduled" }); break; }
case "eval_forms/form": { var max=a.Decimal("max",0.0001m,100000m); var pass=a.Decimal("pass",0,max); var form=new EvaluationForms { Code=a.Text("code",80),Name=a.Text("name",200),FormType=a.Choice("type","instructor","learner","placement"),IsActive=true }; db.Add(form); db.Add(new EvaluationFormVersions { FormId=form.Id,VersionNumber=1,MaxScore=max,MinPass=pass,Status="draft" }); break; }
case "eval_forms/question": { var v=await Find<EvaluationFormVersions>(db,a.Guid("version"),ct); Need(v.Status=="draft","نسخه منتشرشده قابل تغییر نیست."); var weight=a.Decimal("weight",0.0001m,v.MaxScore); var qs=await db.Set<EvaluationQuestions>().Where(x=>x.FormVersionId==v.Id).ToListAsync(ct); Need(qs.Sum(x=>x.Weight)+weight<=v.MaxScore,"بارم بیش از سقف فرم است."); db.Add(new EvaluationQuestions { FormVersionId=v.Id,Position=qs.Count==0?1:qs.Max(x=>x.Position)+1,Prompt=a.Text("prompt",2000),QuestionType="numeric",Weight=weight,Required=true }); break; }
case "eval_forms/publish": { var v=await Find<EvaluationFormVersions>(db,a.Guid("version"),ct); Need(v.Status=="draft","نسخه پیش‌نویس نیست."); var qs=await db.Set<EvaluationQuestions>().Where(x=>x.FormVersionId==v.Id).ToListAsync(ct); Need(qs.Count>0 && qs.Sum(x=>x.Weight)==v.MaxScore,"مجموع بارم باید برابر سقف امتیاز باشد."); v.Status="published"; v.PublishedAt=DateTimeOffset.UtcNow; break; }
case "instructor_eval_assign/assign": { var v=await PublishedForm(db,a.Guid("version"),"instructor",ct); var course=await Find<AcademicCourses>(db,a.Guid("course"),ct); var instructor=a.Guid("instructor"); Need(await db.Set<AcademicCourseInstructors>().AnyAsync(x=>x.CourseId==course.Id && x.InstructorId==instructor,ct),"مدرس به درس تخصیص ندارد."); var start=a.Time("start");var end=a.Time("end");Need(end>start,"بازه نامعتبر است."); db.Add(new EvaluationInstructorEvaluationAssignments { FormVersionId=v.Id,CourseId=course.Id,InstructorId=instructor,AssignedBy=actor,OpensAt=start,ClosesAt=end }); break; }
case "course_survey/assign": { var v=await PublishedForm(db,a.Guid("version"),"learner",ct); var course=await Find<AcademicCourses>(db,a.Guid("course"),ct); var start=a.Time("start");var end=a.Time("end");Need(end>start,"بازه نامعتبر است."); db.Add(new EvaluationCourseSurveyAssignments { FormVersionId=v.Id,CourseId=course.Id,AssignedBy=actor,OpensAt=start,ClosesAt=end }); break; }
case "discount_types/create": { var type=a.Choice("type","percent","fixed"); var limit=type=="percent"?100m:1000000000000m; var p=new FinanceDiscountPolicies { Code=a.Text("code",80),Name=a.Text("name",200),IsActive=true }; var v=new FinanceDiscountPolicyVersions { PolicyId=p.Id,VersionNumber=1,DiscountType=type,GeneralValue=a.Decimal("value",0,limit),SpecialValue=a.Decimal("special",0,limit),Currency=type=="fixed"?"IRR":null,Stackable=a.Choice("stack","no","yes")=="yes" }; var uses=a.Int("limit",0,10000000);var personal=a.Int("perPerson",0,10000000);v.StartsAt=a.OptionalTime("start");v.EndsAt=a.OptionalTime("end");Need(v.StartsAt==null||v.EndsAt==null||v.EndsAt>v.StartsAt,"بازه نامعتبر است.");Need(uses==0||personal==0||personal<=uses,"سقف فردی بیش از سقف کل است.");db.Add(p);db.Add(v);db.Add(new FinanceDiscountLimits {VersionId=v.Id,TotalUses=uses==0?null:uses,PerPersonUses=personal==0?null:personal}); break; }
case "discount_assign/assign": { var version=await Find<FinanceDiscountPolicyVersions>(db,a.Guid("version"),ct); var policy=await Find<FinanceDiscountPolicies>(db,version.PolicyId,ct); Need(policy.IsActive && (version.StartsAt==null||version.StartsAt<=DateTimeOffset.UtcNow) && (version.EndsAt==null||version.EndsAt>DateTimeOffset.UtcNow),"سیاست تخفیف معتبر نیست."); var learner=await Find<PeopleLearnerProfiles>(db,a.Guid("learner"),ct); Need(learner.Status!="inactive","فراگیر غیرفعال است."); db.Add(new FinanceDiscountAssignments { VersionId=version.Id,LearnerId=learner.Id,AssignedBy=actor }); break; }
case "discount_assign/revoke": { var row=await Find<FinanceDiscountAssignments>(db,a.Guid("assignment"),ct); Need(row.RevokedAt==null,"قبلاً لغو شده است."); row.RevokedAt=DateTimeOffset.UtcNow; break; }
case "course_reg_link/draft": { var course=await Find<AcademicCourses>(db,a.Guid("course"),ct); db.Add(new AcademicRegistrationLinks { CourseId=course.Id,Slug=Guid.NewGuid().ToString("N") }); break; }
case "term_schedule_link/draft": { var term=await Term(catalog,a.Guid("term"),ct); db.Add(new AcademicTermScheduleLinks { TermId=term.Id,Slug=Guid.NewGuid().ToString("N") }); break; }
case "center_vision/draft": { var center=a.Guid("center");await Center(org,center,ct);var target=new PlanningCenterTargets {CenterId=center,Year=a.Int("year",1300,1600),Name=a.Text("name",200),StudentGrowthPct=a.Decimal("growth",-100,10000),IncomeGrowthPct=a.Decimal("income",-100,10000),Status="draft"};db.Add(target);{var count=a.Int("count000",0,10000000);target.TargetTotal=checked(target.TargetTotal+count);db.Add(new PlanningTargetBreakdowns {TargetId=target.Id,EducationType="general",ContractType="open",DeliveryType="onsite",TargetCount=count});}{var count=a.Int("count001",0,10000000);target.TargetTotal=checked(target.TargetTotal+count);db.Add(new PlanningTargetBreakdowns {TargetId=target.Id,EducationType="general",ContractType="open",DeliveryType="online",TargetCount=count});}{var count=a.Int("count010",0,10000000);target.TargetTotal=checked(target.TargetTotal+count);db.Add(new PlanningTargetBreakdowns {TargetId=target.Id,EducationType="general",ContractType="contract",DeliveryType="onsite",TargetCount=count});}{var count=a.Int("count011",0,10000000);target.TargetTotal=checked(target.TargetTotal+count);db.Add(new PlanningTargetBreakdowns {TargetId=target.Id,EducationType="general",ContractType="contract",DeliveryType="online",TargetCount=count});}{var count=a.Int("count100",0,10000000);target.TargetTotal=checked(target.TargetTotal+count);db.Add(new PlanningTargetBreakdowns {TargetId=target.Id,EducationType="specialized",ContractType="open",DeliveryType="onsite",TargetCount=count});}{var count=a.Int("count101",0,10000000);target.TargetTotal=checked(target.TargetTotal+count);db.Add(new PlanningTargetBreakdowns {TargetId=target.Id,EducationType="specialized",ContractType="open",DeliveryType="online",TargetCount=count});}{var count=a.Int("count110",0,10000000);target.TargetTotal=checked(target.TargetTotal+count);db.Add(new PlanningTargetBreakdowns {TargetId=target.Id,EducationType="specialized",ContractType="contract",DeliveryType="onsite",TargetCount=count});}{var count=a.Int("count111",0,10000000);target.TargetTotal=checked(target.TargetTotal+count);db.Add(new PlanningTargetBreakdowns {TargetId=target.Id,EducationType="specialized",ContractType="contract",DeliveryType="online",TargetCount=count});} break; }
case "book_requests/submit": { var center=a.Guid("center");var book=a.Guid("book");await Center(org,center,ct);await Book(catalog,book,ct);var r=new InventoryBookRequests {CenterId=center,RequestedBy=actor,Note=a.Text("note",2000),Status="submitted"}; db.Add(r);db.Add(new InventoryRequestLines {RequestId=r.Id,BookId=book,Quantity=a.Int("qty",1,1000000)}); break; }
case "book_requests/decide": { var r=await Find<InventoryBookRequests>(db,a.Guid("request"),ct);Need(r.Status=="submitted","درخواست در وضعیت بررسی نیست.");var decision=a.Choice("decision","approved","rejected");r.Status=decision;db.Add(new InventoryApprovalDecisions {RequestId=r.Id,ReviewerId=actor,Decision=decision,Reason=a.Text("reason",1000)}); break; }
case "book_allocation/post": { var r=await Find<InventoryBookRequests>(db,a.Guid("request"),ct);Need(r.Status=="approved","درخواست تأییدشده نیست.");await Center(org,r.CenterId,ct);var lines=await db.Set<InventoryRequestLines>().Where(x=>x.RequestId==r.Id).ToListAsync(ct);Need(lines.Count>0,"درخواست بدون قلم است.");var allocation=new InventoryAllocations {CenterId=r.CenterId,RequestId=r.Id,AllocatedBy=actor,AllocationDate=DateOnly.FromDateTime(DateTime.UtcNow),OperationKey=a.Operation,Status="posted"};db.Add(allocation);foreach(var l in lines){await Book(catalog,l.BookId,ct);var stock=await db.Set<InventoryCenterStock>().SingleOrDefaultAsync(x=>x.CenterId==r.CenterId && x.BookId==l.BookId,ct);if(stock==null){stock=new InventoryCenterStock {CenterId=r.CenterId,BookId=l.BookId,OnHand=0,Reserved=0,ReorderLevel=0,Version=Guid.NewGuid()};db.Add(stock);}stock.OnHand=checked(stock.OnHand+l.Quantity);stock.Version=Guid.NewGuid();var line=new InventoryAllocationLines {AllocationId=allocation.Id,CenterId=r.CenterId,BookId=l.BookId,StockId=stock.Id,Quantity=l.Quantity};db.Add(line);db.Add(new InventoryStockMovements {StockId=stock.Id,QuantityDelta=l.Quantity,MovementType="allocation",OperationKey=Guid.NewGuid(),ActorId=actor,AllocationLineId=line.Id});}r.Status="fulfilled"; break; }
case "book_sales/quote": { var center=a.Guid("center");var book=a.Guid("book");var person=a.Guid("person");await Center(org,center,ct);var item=await Book(catalog,book,ct);await Person(db,person,ct);var qty=a.Int("qty",1,1000000);var stock=await db.Set<InventoryCenterStock>().SingleOrDefaultAsync(x=>x.CenterId==center && x.BookId==book,ct);Need(stock!=null && stock.OnHand-stock.Reserved>=qty,"موجودی کافی نیست.");var sale=new InventorySales {CenterId=center,BuyerPersonId=person,SellerId=actor,SaleNumber=a.Operation.ToString("N"),Currency="IRR",Status="pending",OperationKey=a.Operation};db.Add(sale);db.Add(new InventorySaleLines {SaleId=sale.Id,CenterId=center,BookId=book,StockId=stock!.Id,Quantity=qty,UnitPrice=item.SellPrice,DiscountAmount=0}); break; }
case "sales_management/cancel": { var sale=await Find<InventorySales>(db,a.Guid("sale"),ct);Need(sale.Status=="pending","فقط سفارش پرداخت‌نشده قابل لغو است.");Need(!await db.Set<FinancePaymentIntents>().AnyAsync(x=>x.SaleId==sale.Id,ct),"سفارش دارای تراکنش پرداخت است.");Need(!await db.Set<InventoryReservations>().AnyAsync(r=>db.Set<InventorySaleLines>().Any(l=>l.Id==r.SaleLineId && l.SaleId==sale.Id),ct),"سفارش دارای رزرو است.");sale.Status="cancelled"; break; }
            default: return Results.NotFound();
            }
            a.EnsureAllConsumed();
            db.Add(new IntegrationIdempotencyRecords { Scope=scope,RequestKey=key,RequestDigest=System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(input.GetRawText())),ExpiresAt=DateTimeOffset.UtcNow.AddYears(1) });
            await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); return Results.NoContent();
        } catch(DomainFailure e){return Results.Conflict(new {message=e.Message});}
          catch(DbUpdateException){return Results.Conflict(new {message="عملیات به دلیل محدودیت داده یا تعارض همزمان ثبت نشد. بازخوانی کنید."});}
          catch(PostgresException e) when(e.SqlState is "40001" or "40P01"){return Results.Conflict(new {message="تعارض همزمان؛ بازخوانی کنید."});}
          catch(OverflowException){return Results.Conflict(new {message="مقدار خارج از محدوده است."});}
        finally {OrganizationEndpoints.WriteGate.Release();}
    }
    private sealed class DomainFailure(string message): Exception(message) { }
    private static void Need(bool condition,string message){if(!condition)throw new DomainFailure(message);}
    private static async Task<T> Find<T>(Phase1DbContext db,Guid id,CancellationToken ct) where T:class => await db.Set<T>().FindAsync(new object[]{id},ct) ?? throw new DomainFailure("رکورد مرتبط موجود نیست.");
    private static async Task Person(Phase1DbContext db,Guid id,CancellationToken ct){Need(await db.Set<PeoplePersons>().AnyAsync(x=>x.Id==id && x.IsActive && !db.Set<IdentityAccounts>().Any(a=>a.PersonId==x.Id && a.Issuer=="mehryar-local-bootstrap"),ct),"شخص فعال نیست یا حساب سیستمی است.");}
    private static async Task Center(OrganizationDbContext db,Guid id,CancellationToken ct){Need(await db.Centers.AnyAsync(x=>x.Id==id && x.IsActive,ct),"مرکز فعال نیست.");}
    private static async Task<Terms> Term(CatalogDbContext db,Guid id,CancellationToken ct)=>await db.Set<Terms>().SingleOrDefaultAsync(x=>x.Id==id&&!x.IsArchived,ct)??throw new DomainFailure("ترم فعال نیست.");
    private static async Task<BooksList> Book(CatalogDbContext db,Guid id,CancellationToken ct)=>await db.Set<BooksList>().SingleOrDefaultAsync(x=>x.Id==id&&!x.IsArchived,ct)??throw new DomainFailure("کتاب فعال نیست.");
    private static async Task<EvaluationFormVersions> PublishedForm(Phase1DbContext db,Guid id,string type,CancellationToken ct){var v=await Find<EvaluationFormVersions>(db,id,ct);var f=await Find<EvaluationForms>(db,v.FormId,ct);Need(v.Status=="published"&&f.IsActive&&f.FormType==type,"نسخه منتشرشده معتبر نیست.");return v;}
    private sealed class Arguments
    {
        private readonly Dictionary<string,JsonElement> data=new(StringComparer.Ordinal);
        public Guid Operation {get;}
        public Arguments(JsonElement input){Need(input.ValueKind==JsonValueKind.Object,"درخواست نامعتبر است.");foreach(var x in input.EnumerateObject())Need(data.TryAdd(x.Name,x.Value),"فیلد تکراری است.");Operation=Guid("operationKey");}
        public string Text(string name,int max){Need(data.Remove(name,out var v)&&v.ValueKind==JsonValueKind.String,"فیلد الزامی: "+name);var s=v.GetString()!.Trim();Need(s.Length>0&&s.Length<=max,"طول نامعتبر: "+name);return s;}
        public Guid Guid(string name){var s=Text(name,36);Need(System.Guid.TryParseExact(s,"D",out var id)&&id!=System.Guid.Empty,"شناسه نامعتبر: "+name);return id;}
        public string Choice(string name,params string[] options){var s=Text(name,80);Need(options.Contains(s,StringComparer.Ordinal),"گزینه نامعتبر: "+name);return s;}
        public int Int(string name,int min,int max){var s=Text(name,20);Need(int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out var i)&&i>=min&&i<=max,"عدد نامعتبر: "+name);return i;}
        public decimal Decimal(string name,decimal min,decimal max){var s=Text(name,40);Need(decimal.TryParse(s,NumberStyles.AllowDecimalPoint|NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var d)&&d>=min&&d<=max&&decimal.Round(d,4)==d,"مقدار نامعتبر: "+name);return d;}
        public DateOnly Date(string name){var s=Text(name,10);Need(DateOnly.TryParseExact(s,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var d),"تاریخ نامعتبر: "+name);return d;}
        public DateTimeOffset Time(string name){var s=Text(name,40);Need(s.EndsWith("Z",StringComparison.Ordinal)&&DateTimeOffset.TryParse(s,CultureInfo.InvariantCulture,DateTimeStyles.AssumeUniversal,out _),"زمان UTC نامعتبر: "+name);return DateTimeOffset.Parse(s,CultureInfo.InvariantCulture).ToUniversalTime();}
        public DateTimeOffset? OptionalTime(string name){Need(data.Remove(name,out var v)&&v.ValueKind==JsonValueKind.String,"فیلد نامعتبر: "+name);var value=v.GetString()!;if(value.Length==0)return null;Need(value.Length<=40&&value.EndsWith("Z",StringComparison.Ordinal)&&DateTimeOffset.TryParse(value,CultureInfo.InvariantCulture,DateTimeStyles.AssumeUniversal,out _),"زمان UTC نامعتبر است.");return DateTimeOffset.Parse(value,CultureInfo.InvariantCulture).ToUniversalTime();}
        public void EnsureAllConsumed(){Need(data.Count==0,"فیلدهای اضافی مجاز نیستند.");}
    }
}
