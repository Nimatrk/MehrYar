// Generated from database/phase1-model.py. Do not edit by hand.
#nullable enable
namespace MehrYar.Api.Modules.Phase1Data;

public sealed class UnitRef { public Guid Id { get; set; } }
public sealed class CenterRef { public Guid Id { get; set; } }
public sealed class BuildingRef { public Guid Id { get; set; } }
public sealed class ClassroomRef { public Guid Id { get; set; } }
public sealed class EduGroupRef { public Guid Id { get; set; } }
public sealed class TermRef { public Guid Id { get; set; } }
public sealed class EducationDefRef { public Guid Id { get; set; } }
public sealed class GradingPatternRef { public Guid Id { get; set; } }
public sealed class JobDefRef { public Guid Id { get; set; } }
public sealed class AcquaintanceDefRef { public Guid Id { get; set; } }
public sealed class EmploymentInsuranceRef { public Guid Id { get; set; } }
public sealed class BookRef { public Guid Id { get; set; } }
public sealed class CertificateTypeRef { public Guid Id { get; set; } }
public sealed class ObjectionDefRef { public Guid Id { get; set; } }

public sealed class PeoplePersons
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public byte[]? NationalIdDigest { get; set; }
    public byte[]? NationalIdCiphertext { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? FatherName { get; set; }
    public byte[]? MobileCiphertext { get; set; }
    public byte[]? EmailCiphertext { get; set; }
    public byte[]? BirthDateCiphertext { get; set; }
    public string? Gender { get; set; }
    public string? MaritalStatus { get; set; }
    public bool IsActive { get; set; }
}

public sealed class IdentityAccounts
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid PersonId { get; set; }
    public string Issuer { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset? LastLoginAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class IdentityRoles
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

public sealed class IdentityPermissions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public sealed class IdentityRolePermissions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
}

public sealed class IdentityScopeGrants
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid AccountId { get; set; }
    public Guid RoleId { get; set; }
    public Guid? UnitId { get; set; }
    public Guid? CenterId { get; set; }
    public Guid GrantedBy { get; set; }
    public DateTimeOffset ValidFrom { get; set; }
    public DateTimeOffset? ValidUntil { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class IdentityAccountStates
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid AccountId { get; set; }
    public Guid ActorId { get; set; }
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}

public sealed class IdentityActivationChallenges
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid AccountId { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public byte[] TokenDigest { get; set; } = Array.Empty<byte>();
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? ConsumedAt { get; set; }
    public int AttemptCount { get; set; }
}

public sealed class IdentitySessions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid AccountId { get; set; }
    public byte[] SessionDigest { get; set; } = Array.Empty<byte>();
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class IdentityAccountSecurityEvents
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid? AccountId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public string Outcome { get; set; } = string.Empty;
}

public sealed class IntegrationSecretRefs
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Provider { get; set; } = string.Empty;
    public string SecretLocator { get; set; } = string.Empty;
    public string? Version { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class FinanceBankAccounts
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid CenterId { get; set; }
    public string AccountType { get; set; } = string.Empty;
    public string Usage { get; set; } = string.Empty;
    public byte[] IbanCiphertext { get; set; } = Array.Empty<byte>();
    public byte[] IbanDigest { get; set; } = Array.Empty<byte>();
    public byte[]? AccountNumberCiphertext { get; set; }
    public byte[]? CardNumberCiphertext { get; set; }
    public string? BankName { get; set; }
    public string? Branch { get; set; }
    public bool IsActive { get; set; }
}

public sealed class FinancePosTerminals
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid BankAccountId { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string TerminalCode { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public string? ConnectionType { get; set; }
    public bool IsActive { get; set; }
}

public sealed class FinanceGatewayConfigs
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid BankAccountId { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string MerchantCode { get; set; } = string.Empty;
    public Guid SecretRefId { get; set; }
    public bool IsActive { get; set; }
}

public sealed class FinanceAnnualCompensationRules
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public int Year { get; set; }
    public decimal MonthlySalary { get; set; }
    public decimal TaxExemption { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public sealed class FinanceTaxBrackets
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid RuleId { get; set; }
    public decimal LowerBound { get; set; }
    public decimal? UpperBound { get; set; }
    public decimal Rate { get; set; }
}

public sealed class PeopleInstructorProfiles
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid PersonId { get; set; }
    public Guid? EducationId { get; set; }
    public string? Major { get; set; }
    public string? University { get; set; }
    public string? EnglishLevel { get; set; }
    public Guid? JobId { get; set; }
    public Guid? EmploymentStatusId { get; set; }
    public Guid? ComputerLevelId { get; set; }
    public string? FinancialFileStatus { get; set; }
    public DateOnly? StartDate { get; set; }
    public string? Website { get; set; }
    public string? Skills { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class PeopleQualifications
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid InstructorId { get; set; }
    public Guid? EducationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Issuer { get; set; }
    public DateOnly? IssuedOn { get; set; }
    public string? EvidenceRef { get; set; }
}

public sealed class PeopleInstructorBankRefs
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid InstructorId { get; set; }
    public byte[] IbanCiphertext { get; set; } = Array.Empty<byte>();
    public byte[] IbanDigest { get; set; } = Array.Empty<byte>();
    public byte[]? CardCiphertext { get; set; }
    public string? BankName { get; set; }
    public bool IsActive { get; set; }
}

public sealed class PeopleInstructorApplications
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid PersonId { get; set; }
    public Guid CenterId { get; set; }
    public DateTimeOffset SubmittedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public sealed class PeopleApplicationDecisions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid ApplicationId { get; set; }
    public Guid ReviewerId { get; set; }
    public string Decision { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public sealed class PeopleConversionEvents
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid ApplicationId { get; set; }
    public Guid InstructorId { get; set; }
    public Guid ActorId { get; set; }
}

public sealed class PeopleExaminerAssignments
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid PersonId { get; set; }
    public Guid CenterId { get; set; }
    public string Specialty { get; set; } = string.Empty;
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidUntil { get; set; }
}

public sealed class PeopleLearnerProfiles
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid PersonId { get; set; }
    public Guid? EducationId { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class PeopleStudentProfiles
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid LearnerId { get; set; }
    public byte[]? StudentCodeCiphertext { get; set; }
    public string University { get; set; } = string.Empty;
    public string? Major { get; set; }
}

public sealed class PeopleRestrictionCategories
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

public sealed class PeopleLearnerRestrictions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid LearnerId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid RequestedBy { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset ValidFrom { get; set; }
    public DateTimeOffset? ValidUntil { get; set; }
}

public sealed class PeopleRestrictionDecisions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid RestrictionId { get; set; }
    public Guid ReviewerId { get; set; }
    public string Decision { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public sealed class AcademicCourseDefinitions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid EduGroupId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public Guid? GradingPatternId { get; set; }
    public bool IsActive { get; set; }
}

public sealed class AcademicCourses
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid DefinitionId { get; set; }
    public Guid TermId { get; set; }
    public string Code { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class AcademicCourseInstructors
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid CourseId { get; set; }
    public Guid InstructorId { get; set; }
    public string Role { get; set; } = string.Empty;
}

public sealed class AcademicEnrollments
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid CourseId { get; set; }
    public Guid LearnerId { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class AcademicCalendarRules
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid CourseId { get; set; }
    public DateOnly StartDate { get; set; }
    public int SessionCount { get; set; }
    public bool IncludeFridays { get; set; }
    public string Timezone { get; set; } = string.Empty;
}

public sealed class AcademicCalendarRuleDays
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid RuleId { get; set; }
    public int DayOfWeek { get; set; }
    public int StartMinute { get; set; }
    public int DurationMinutes { get; set; }
}

public sealed class AcademicClassSessions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid CourseId { get; set; }
    public Guid? ClassroomId { get; set; }
    public Guid InstructorId { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class AcademicSessionConflicts
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid SessionId { get; set; }
    public Guid ConflictingSessionId { get; set; }
    public string ConflictType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid? ResolvedBy { get; set; }
    public string? Reason { get; set; }
}

public sealed class AcademicInstructorAvailabilitySlots
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid InstructorId { get; set; }
    public Guid CenterId { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class AcademicClassroomAvailabilitySlots
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid ClassroomId { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public bool Available { get; set; }
}

public sealed class AcademicRegistrationLinks
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid CourseId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public DateTimeOffset? ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
}

public sealed class AcademicTermScheduleLinks
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid TermId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public DateTimeOffset? PublishedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class EvaluationForms
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string FormType { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public sealed class EvaluationFormVersions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid FormId { get; set; }
    public int VersionNumber { get; set; }
    public decimal MaxScore { get; set; }
    public decimal MinPass { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset? PublishedAt { get; set; }
}

public sealed class EvaluationQuestions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid FormVersionId { get; set; }
    public int Position { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public bool Required { get; set; }
}

public sealed class EvaluationAnswerOptions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid QuestionId { get; set; }
    public int Position { get; set; }
    public string Label { get; set; } = string.Empty;
    public decimal Score { get; set; }
}

public sealed class EvaluationInstructorEvaluationAssignments
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid FormVersionId { get; set; }
    public Guid CourseId { get; set; }
    public Guid InstructorId { get; set; }
    public Guid AssignedBy { get; set; }
    public DateTimeOffset OpensAt { get; set; }
    public DateTimeOffset ClosesAt { get; set; }
}

public sealed class EvaluationCourseSurveyAssignments
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid FormVersionId { get; set; }
    public Guid CourseId { get; set; }
    public Guid AssignedBy { get; set; }
    public DateTimeOffset OpensAt { get; set; }
    public DateTimeOffset ClosesAt { get; set; }
}

public sealed class EvaluationSurveyResponses
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid AssignmentId { get; set; }
    public Guid FormVersionId { get; set; }
    public Guid CourseId { get; set; }
    public Guid LearnerId { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
}

public sealed class EvaluationSurveyAnswers
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid ResponseId { get; set; }
    public Guid FormVersionId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid? OptionId { get; set; }
    public string? TextAnswer { get; set; }
    public decimal? NumericAnswer { get; set; }
}

public sealed class EvaluationInstructorEvaluationResponses
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid AssignmentId { get; set; }
    public Guid FormVersionId { get; set; }
    public Guid EvaluatorId { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public decimal? TotalScore { get; set; }
}

public sealed class EvaluationInstructorEvaluationAnswers
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid ResponseId { get; set; }
    public Guid FormVersionId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid? OptionId { get; set; }
    public string? TextAnswer { get; set; }
    public decimal? NumericAnswer { get; set; }
}

public sealed class FinanceDiscountPolicies
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public sealed class FinanceDiscountPolicyVersions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid PolicyId { get; set; }
    public int VersionNumber { get; set; }
    public string DiscountType { get; set; } = string.Empty;
    public decimal GeneralValue { get; set; }
    public decimal? SpecialValue { get; set; }
    public string? Currency { get; set; }
    public bool Stackable { get; set; }
    public DateTimeOffset? StartsAt { get; set; }
    public DateTimeOffset? EndsAt { get; set; }
}

public sealed class FinanceDiscountLimits
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid VersionId { get; set; }
    public int? TotalUses { get; set; }
    public int? PerPersonUses { get; set; }
}

public sealed class FinanceDiscountImportBatches
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid VersionId { get; set; }
    public Guid RequestedBy { get; set; }
    public byte[] SourceDigest { get; set; } = Array.Empty<byte>();
    public string Status { get; set; } = string.Empty;
}

public sealed class FinanceDiscountAssignments
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid VersionId { get; set; }
    public Guid LearnerId { get; set; }
    public Guid? ImportBatchId { get; set; }
    public Guid AssignedBy { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class PlanningCenterTargets
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid CenterId { get; set; }
    public int Year { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TargetTotal { get; set; }
    public decimal StudentGrowthPct { get; set; }
    public decimal IncomeGrowthPct { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class PlanningTargetBreakdowns
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid TargetId { get; set; }
    public string EducationType { get; set; } = string.Empty;
    public string ContractType { get; set; } = string.Empty;
    public string DeliveryType { get; set; } = string.Empty;
    public int TargetCount { get; set; }
}

public sealed class InventoryCenterStock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid CenterId { get; set; }
    public Guid BookId { get; set; }
    public int OnHand { get; set; }
    public int Reserved { get; set; }
    public int ReorderLevel { get; set; }
    public Guid Version { get; set; }
}

public sealed class InventoryBookRequests
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid CenterId { get; set; }
    public Guid RequestedBy { get; set; }
    public string? Note { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class InventoryRequestLines
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid RequestId { get; set; }
    public Guid BookId { get; set; }
    public int Quantity { get; set; }
}

public sealed class InventoryApprovalDecisions
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid RequestId { get; set; }
    public Guid ReviewerId { get; set; }
    public string Decision { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public sealed class InventoryAllocations
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid CenterId { get; set; }
    public Guid? RequestId { get; set; }
    public Guid AllocatedBy { get; set; }
    public DateOnly AllocationDate { get; set; }
    public Guid OperationKey { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class InventoryAllocationLines
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid AllocationId { get; set; }
    public Guid CenterId { get; set; }
    public Guid BookId { get; set; }
    public Guid StockId { get; set; }
    public int Quantity { get; set; }
}

public sealed class InventorySales
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid CenterId { get; set; }
    public Guid BuyerPersonId { get; set; }
    public Guid SellerId { get; set; }
    public string SaleNumber { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid OperationKey { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}

public sealed class InventorySaleLines
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid SaleId { get; set; }
    public Guid CenterId { get; set; }
    public Guid BookId { get; set; }
    public Guid StockId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
}

public sealed class InventoryReservations
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid SaleLineId { get; set; }
    public Guid StockId { get; set; }
    public int Quantity { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class FinancePaymentIntents
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid SaleId { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public Guid OperationKey { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class FinancePaymentEvents
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid IntentId { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string ExternalEventId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public DateTimeOffset? VerifiedAt { get; set; }
}

public sealed class FinanceRedemptionEvents
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid AssignmentId { get; set; }
    public Guid SaleId { get; set; }
    public decimal Amount { get; set; }
    public Guid OperationKey { get; set; }
}

public sealed class InventoryAmendments
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid SaleId { get; set; }
    public Guid RequestedBy { get; set; }
    public Guid? ApprovedBy { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid OperationKey { get; set; }
}

public sealed class InventoryStockMovements
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid StockId { get; set; }
    public int QuantityDelta { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public Guid OperationKey { get; set; }
    public Guid ActorId { get; set; }
    public Guid? AllocationLineId { get; set; }
    public Guid? SaleLineId { get; set; }
    public Guid? AmendmentId { get; set; }
}

public sealed class IntegrationOutboxMessages
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string EventType { get; set; } = string.Empty;
    public Guid AggregateId { get; set; }
    public string Payload { get; set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset AvailableAt { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public int Attempts { get; set; }
    public string? LastErrorCode { get; set; }
}

public sealed class IntegrationInboxMessages
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Consumer { get; set; } = string.Empty;
    public Guid MessageId { get; set; }
    public DateTimeOffset ProcessedAt { get; set; }
}

public sealed class IntegrationIdempotencyRecords
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Scope { get; set; } = string.Empty;
    public string RequestKey { get; set; } = string.Empty;
    public byte[] RequestDigest { get; set; } = Array.Empty<byte>();
    public Guid? ResourceId { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
}

public sealed class IntegrationNotificationJobs
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid RecipientPersonId { get; set; }
    public string Channel { get; set; } = string.Empty;
    public string TemplateCode { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid OperationKey { get; set; }
    public DateTimeOffset AvailableAt { get; set; }
    public DateTimeOffset? SentAt { get; set; }
    public int Attempts { get; set; }
}

public sealed class IntegrationExternalSyncJobs
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Provider { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public Guid OperationKey { get; set; }
    public string Status { get; set; } = string.Empty;
    public int Attempts { get; set; }
    public DateTimeOffset? NextAttemptAt { get; set; }
    public string? ExternalReference { get; set; }
}
