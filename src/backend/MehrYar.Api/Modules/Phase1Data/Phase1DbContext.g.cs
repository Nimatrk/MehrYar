// Generated from database/phase1-model.py. Do not edit by hand.
using Microsoft.EntityFrameworkCore;
using MehrYar.Api.Modules.Audit;
namespace MehrYar.Api.Modules.Phase1Data;

public sealed class Phase1DbContext(DbContextOptions<Phase1DbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        AuditEvent.Configure(modelBuilder, false);
        modelBuilder.Entity<UnitRef>(e => { e.ToTable("units", "organization", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<CenterRef>(e => { e.ToTable("centers", "organization", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<BuildingRef>(e => { e.ToTable("buildings", "organization", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<ClassroomRef>(e => { e.ToTable("classrooms", "organization", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<EduGroupRef>(e => { e.ToTable("edu_groups", "catalog", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<TermRef>(e => { e.ToTable("terms", "catalog", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<EducationDefRef>(e => { e.ToTable("education_defs", "catalog", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<GradingPatternRef>(e => { e.ToTable("grading_patterns", "catalog", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<JobDefRef>(e => { e.ToTable("job_defs", "catalog", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<AcquaintanceDefRef>(e => { e.ToTable("acquaintance_defs", "catalog", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<EmploymentInsuranceRef>(e => { e.ToTable("employment_insurance", "catalog", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<BookRef>(e => { e.ToTable("books_list", "catalog", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<CertificateTypeRef>(e => { e.ToTable("certificate_types", "catalog", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<ObjectionDefRef>(e => { e.ToTable("objection_defs", "catalog", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        modelBuilder.Entity<PeoplePersons>(e =>
        {
            e.ToTable("persons", "people", t => { t.HasCheckConstraint("ck_persons_1", "length(national_id_digest) = 32"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.NationalIdDigest).HasColumnName("national_id_digest");
            e.Property(x => x.NationalIdCiphertext).HasColumnName("national_id_ciphertext");
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(200);
            e.Property(x => x.FatherName).HasColumnName("father_name").HasMaxLength(150);
            e.Property(x => x.MobileCiphertext).HasColumnName("mobile_ciphertext");
            e.Property(x => x.EmailCiphertext).HasColumnName("email_ciphertext");
            e.Property(x => x.BirthDateCiphertext).HasColumnName("birth_date_ciphertext");
            e.Property(x => x.Gender).HasColumnName("gender").HasMaxLength(32);
            e.Property(x => x.MaritalStatus).HasColumnName("marital_status").HasMaxLength(32);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => x.NationalIdDigest).IsUnique();
        });
        modelBuilder.Entity<IdentityAccounts>(e =>
        {
            e.ToTable("accounts", "identity", t => { t.HasCheckConstraint("ck_accounts_1", "status IN ('pending','active','suspended','revoked')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.PersonId).HasColumnName("person_id");
            e.HasOne<PeoplePersons>().WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Issuer).HasColumnName("issuer").HasMaxLength(300);
            e.Property(x => x.Subject).HasColumnName("subject").HasMaxLength(300);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.Property(x => x.LastLoginAt).HasColumnName("last_login_at");
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            e.HasIndex(x => new { x.Issuer, x.Subject }).IsUnique();
            e.HasIndex(x => x.PersonId).IsUnique();
        });
        modelBuilder.Entity<IdentityRoles>(e =>
        {
            e.ToTable("roles", "identity");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(80);
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(150);
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(1000);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => x.Code).IsUnique();
        });
        modelBuilder.Entity<IdentityPermissions>(e =>
        {
            e.ToTable("permissions", "identity");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(150);
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(1000);
            e.HasIndex(x => x.Code).IsUnique();
        });
        modelBuilder.Entity<IdentityRolePermissions>(e =>
        {
            e.ToTable("role_permissions", "identity");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.RoleId).HasColumnName("role_id");
            e.HasOne<IdentityRoles>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.PermissionId).HasColumnName("permission_id");
            e.HasOne<IdentityPermissions>().WithMany().HasForeignKey(x => x.PermissionId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.RoleId, x.PermissionId }).IsUnique();
        });
        modelBuilder.Entity<IdentityScopeGrants>(e =>
        {
            e.ToTable("scope_grants", "identity", t => { t.HasCheckConstraint("ck_scope_grants_1", "NOT (unit_id IS NOT NULL AND center_id IS NOT NULL)"); t.HasCheckConstraint("ck_scope_grants_2", "valid_until IS NULL OR valid_until > valid_from"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.AccountId).HasColumnName("account_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.RoleId).HasColumnName("role_id");
            e.HasOne<IdentityRoles>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.UnitId).HasColumnName("unit_id");
            e.HasOne<UnitRef>().WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.GrantedBy).HasColumnName("granted_by");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.GrantedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ValidFrom).HasColumnName("valid_from");
            e.Property(x => x.ValidUntil).HasColumnName("valid_until");
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            e.HasIndex(x => new { x.AccountId, x.RevokedAt });
        });
        modelBuilder.Entity<IdentityAccountStates>(e =>
        {
            e.ToTable("account_states", "identity", t => { t.HasCheckConstraint("ck_account_states_1", "new_status IN ('pending','active','suspended','revoked')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.AccountId).HasColumnName("account_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ActorId).HasColumnName("actor_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.PreviousStatus).HasColumnName("previous_status").HasMaxLength(24);
            e.Property(x => x.NewStatus).HasColumnName("new_status").HasMaxLength(24);
            e.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(1000);
            e.HasIndex(x => new { x.AccountId, x.CreatedAtUtc });
        });
        modelBuilder.Entity<IdentityActivationChallenges>(e =>
        {
            e.ToTable("activation_challenges", "identity", t => { t.HasCheckConstraint("ck_activation_challenges_1", "length(token_digest) = 32"); t.HasCheckConstraint("ck_activation_challenges_2", "expires_at > created_at_utc"); t.HasCheckConstraint("ck_activation_challenges_3", "attempt_count >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.AccountId).HasColumnName("account_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Purpose).HasColumnName("purpose").HasMaxLength(40);
            e.Property(x => x.TokenDigest).HasColumnName("token_digest");
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at");
            e.Property(x => x.ConsumedAt).HasColumnName("consumed_at");
            e.Property(x => x.AttemptCount).HasColumnName("attempt_count");
            e.HasIndex(x => x.TokenDigest).IsUnique();
        });
        modelBuilder.Entity<IdentitySessions>(e =>
        {
            e.ToTable("sessions", "identity", t => { t.HasCheckConstraint("ck_sessions_1", "length(session_digest) = 32"); t.HasCheckConstraint("ck_sessions_2", "expires_at > created_at_utc"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.AccountId).HasColumnName("account_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SessionDigest).HasColumnName("session_digest");
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at");
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            e.HasIndex(x => x.SessionDigest).IsUnique();
            e.HasIndex(x => new { x.AccountId, x.RevokedAt });
        });
        modelBuilder.Entity<IdentityAccountSecurityEvents>(e =>
        {
            e.ToTable("account_security_events", "identity");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.AccountId).HasColumnName("account_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.EventType).HasColumnName("event_type").HasMaxLength(80);
            e.Property(x => x.CorrelationId).HasColumnName("correlation_id").HasMaxLength(100);
            e.Property(x => x.Outcome).HasColumnName("outcome").HasMaxLength(30);
            e.HasIndex(x => new { x.AccountId, x.CreatedAtUtc });
        });
        modelBuilder.Entity<IntegrationSecretRefs>(e =>
        {
            e.ToTable("secret_refs", "integration");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.Provider).HasColumnName("provider").HasMaxLength(80);
            e.Property(x => x.SecretLocator).HasColumnName("secret_locator").HasMaxLength(400);
            e.Property(x => x.Version).HasColumnName("version").HasMaxLength(80);
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            e.HasIndex(x => new { x.Provider, x.SecretLocator }).IsUnique();
        });
        modelBuilder.Entity<FinanceBankAccounts>(e =>
        {
            e.ToTable("bank_accounts", "finance", t => { t.HasCheckConstraint("ck_bank_accounts_1", "length(iban_digest) = 32"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.AccountType).HasColumnName("account_type").HasMaxLength(50);
            e.Property(x => x.Usage).HasColumnName("usage").HasMaxLength(80);
            e.Property(x => x.IbanCiphertext).HasColumnName("iban_ciphertext");
            e.Property(x => x.IbanDigest).HasColumnName("iban_digest");
            e.Property(x => x.AccountNumberCiphertext).HasColumnName("account_number_ciphertext");
            e.Property(x => x.CardNumberCiphertext).HasColumnName("card_number_ciphertext");
            e.Property(x => x.BankName).HasColumnName("bank_name").HasMaxLength(150);
            e.Property(x => x.Branch).HasColumnName("branch").HasMaxLength(150);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => new { x.CenterId, x.IbanDigest }).IsUnique();
        });
        modelBuilder.Entity<FinancePosTerminals>(e =>
        {
            e.ToTable("pos_terminals", "finance");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.BankAccountId).HasColumnName("bank_account_id");
            e.HasOne<FinanceBankAccounts>().WithMany().HasForeignKey(x => x.BankAccountId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Provider).HasColumnName("provider").HasMaxLength(80);
            e.Property(x => x.TerminalCode).HasColumnName("terminal_code").HasMaxLength(100);
            e.Property(x => x.SerialNumber).HasColumnName("serial_number").HasMaxLength(100);
            e.Property(x => x.ConnectionType).HasColumnName("connection_type").HasMaxLength(40);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => new { x.Provider, x.TerminalCode }).IsUnique();
        });
        modelBuilder.Entity<FinanceGatewayConfigs>(e =>
        {
            e.ToTable("gateway_configs", "finance");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.BankAccountId).HasColumnName("bank_account_id");
            e.HasOne<FinanceBankAccounts>().WithMany().HasForeignKey(x => x.BankAccountId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Provider).HasColumnName("provider").HasMaxLength(80);
            e.Property(x => x.MerchantCode).HasColumnName("merchant_code").HasMaxLength(150);
            e.Property(x => x.SecretRefId).HasColumnName("secret_ref_id");
            e.HasOne<IntegrationSecretRefs>().WithMany().HasForeignKey(x => x.SecretRefId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => new { x.Provider, x.MerchantCode }).IsUnique();
        });
        modelBuilder.Entity<FinanceAnnualCompensationRules>(e =>
        {
            e.ToTable("annual_compensation_rules", "finance", t => { t.HasCheckConstraint("ck_annual_compensation_rules_1", "year > 0"); t.HasCheckConstraint("ck_annual_compensation_rules_2", "monthly_salary >= 0"); t.HasCheckConstraint("ck_annual_compensation_rules_3", "tax_exemption >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.Year).HasColumnName("year");
            e.Property(x => x.MonthlySalary).HasColumnName("monthly_salary").HasPrecision(19, 4);
            e.Property(x => x.TaxExemption).HasColumnName("tax_exemption").HasPrecision(19, 4);
            e.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20);
            e.HasIndex(x => new { x.Year, x.Currency }).IsUnique();
        });
        modelBuilder.Entity<FinanceTaxBrackets>(e =>
        {
            e.ToTable("tax_brackets", "finance", t => { t.HasCheckConstraint("ck_tax_brackets_1", "lower_bound >= 0"); t.HasCheckConstraint("ck_tax_brackets_2", "upper_bound IS NULL OR upper_bound > lower_bound"); t.HasCheckConstraint("ck_tax_brackets_3", "rate BETWEEN 0 AND 100"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.RuleId).HasColumnName("rule_id");
            e.HasOne<FinanceAnnualCompensationRules>().WithMany().HasForeignKey(x => x.RuleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.LowerBound).HasColumnName("lower_bound").HasPrecision(19, 4);
            e.Property(x => x.UpperBound).HasColumnName("upper_bound").HasPrecision(19, 4);
            e.Property(x => x.Rate).HasColumnName("rate").HasPrecision(19, 4);
            e.HasIndex(x => new { x.RuleId, x.LowerBound }).IsUnique();
        });
        modelBuilder.Entity<PeopleInstructorProfiles>(e =>
        {
            e.ToTable("instructor_profiles", "people", t => { t.HasCheckConstraint("ck_instructor_profiles_1", "status IN ('pending','active','inactive')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.PersonId).HasColumnName("person_id");
            e.HasOne<PeoplePersons>().WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.EducationId).HasColumnName("education_id");
            e.HasOne<EducationDefRef>().WithMany().HasForeignKey(x => x.EducationId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Major).HasColumnName("major").HasMaxLength(200);
            e.Property(x => x.University).HasColumnName("university").HasMaxLength(200);
            e.Property(x => x.EnglishLevel).HasColumnName("english_level").HasMaxLength(80);
            e.Property(x => x.JobId).HasColumnName("job_id");
            e.HasOne<JobDefRef>().WithMany().HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.EmploymentStatusId).HasColumnName("employment_status_id");
            e.HasOne<JobDefRef>().WithMany().HasForeignKey(x => x.EmploymentStatusId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ComputerLevelId).HasColumnName("computer_level_id");
            e.HasOne<AcquaintanceDefRef>().WithMany().HasForeignKey(x => x.ComputerLevelId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.FinancialFileStatus).HasColumnName("financial_file_status").HasMaxLength(40);
            e.Property(x => x.StartDate).HasColumnName("start_date");
            e.Property(x => x.Website).HasColumnName("website").HasMaxLength(500);
            e.Property(x => x.Skills).HasColumnName("skills").HasMaxLength(2000);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasIndex(x => x.PersonId).IsUnique();
        });
        modelBuilder.Entity<PeopleQualifications>(e =>
        {
            e.ToTable("qualifications", "people");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.InstructorId).HasColumnName("instructor_id");
            e.HasOne<PeopleInstructorProfiles>().WithMany().HasForeignKey(x => x.InstructorId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.EducationId).HasColumnName("education_id");
            e.HasOne<EducationDefRef>().WithMany().HasForeignKey(x => x.EducationId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(200);
            e.Property(x => x.Issuer).HasColumnName("issuer").HasMaxLength(200);
            e.Property(x => x.IssuedOn).HasColumnName("issued_on");
            e.Property(x => x.EvidenceRef).HasColumnName("evidence_ref").HasMaxLength(400);
        });
        modelBuilder.Entity<PeopleInstructorBankRefs>(e =>
        {
            e.ToTable("instructor_bank_refs", "people", t => { t.HasCheckConstraint("ck_instructor_bank_refs_1", "length(iban_digest) = 32"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.InstructorId).HasColumnName("instructor_id");
            e.HasOne<PeopleInstructorProfiles>().WithMany().HasForeignKey(x => x.InstructorId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.IbanCiphertext).HasColumnName("iban_ciphertext");
            e.Property(x => x.IbanDigest).HasColumnName("iban_digest");
            e.Property(x => x.CardCiphertext).HasColumnName("card_ciphertext");
            e.Property(x => x.BankName).HasColumnName("bank_name").HasMaxLength(150);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => new { x.InstructorId, x.IbanDigest }).IsUnique();
        });
        modelBuilder.Entity<PeopleInstructorApplications>(e =>
        {
            e.ToTable("instructor_applications", "people", t => { t.HasCheckConstraint("ck_instructor_applications_1", "status IN ('pending','approved','rejected','withdrawn')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.PersonId).HasColumnName("person_id");
            e.HasOne<PeoplePersons>().WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SubmittedAt).HasColumnName("submitted_at");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.Property(x => x.Note).HasColumnName("note").HasMaxLength(2000);
            e.HasIndex(x => new { x.CenterId, x.Status });
        });
        modelBuilder.Entity<PeopleApplicationDecisions>(e =>
        {
            e.ToTable("application_decisions", "people", t => { t.HasCheckConstraint("ck_application_decisions_1", "decision IN ('approved','rejected','returned')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.ApplicationId).HasColumnName("application_id");
            e.HasOne<PeopleInstructorApplications>().WithMany().HasForeignKey(x => x.ApplicationId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ReviewerId).HasColumnName("reviewer_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.ReviewerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Decision).HasColumnName("decision").HasMaxLength(24);
            e.Property(x => x.Note).HasColumnName("note").HasMaxLength(2000);
        });
        modelBuilder.Entity<PeopleConversionEvents>(e =>
        {
            e.ToTable("conversion_events", "people");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.ApplicationId).HasColumnName("application_id");
            e.HasOne<PeopleInstructorApplications>().WithMany().HasForeignKey(x => x.ApplicationId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.InstructorId).HasColumnName("instructor_id");
            e.HasOne<PeopleInstructorProfiles>().WithMany().HasForeignKey(x => x.InstructorId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ActorId).HasColumnName("actor_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.ApplicationId).IsUnique();
        });
        modelBuilder.Entity<PeopleExaminerAssignments>(e =>
        {
            e.ToTable("examiner_assignments", "people", t => { t.HasCheckConstraint("ck_examiner_assignments_1", "valid_until IS NULL OR valid_until >= valid_from"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.PersonId).HasColumnName("person_id");
            e.HasOne<PeoplePersons>().WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Specialty).HasColumnName("specialty").HasMaxLength(200);
            e.Property(x => x.ValidFrom).HasColumnName("valid_from");
            e.Property(x => x.ValidUntil).HasColumnName("valid_until");
            e.HasIndex(x => new { x.PersonId, x.CenterId, x.Specialty, x.ValidFrom }).IsUnique();
        });
        modelBuilder.Entity<PeopleLearnerProfiles>(e =>
        {
            e.ToTable("learner_profiles", "people", t => { t.HasCheckConstraint("ck_learner_profiles_1", "status IN ('pending','active','inactive')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.PersonId).HasColumnName("person_id");
            e.HasOne<PeoplePersons>().WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.EducationId).HasColumnName("education_id");
            e.HasOne<EducationDefRef>().WithMany().HasForeignKey(x => x.EducationId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasIndex(x => x.PersonId).IsUnique();
        });
        modelBuilder.Entity<PeopleStudentProfiles>(e =>
        {
            e.ToTable("student_profiles", "people");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.LearnerId).HasColumnName("learner_id");
            e.HasOne<PeopleLearnerProfiles>().WithMany().HasForeignKey(x => x.LearnerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.StudentCodeCiphertext).HasColumnName("student_code_ciphertext");
            e.Property(x => x.University).HasColumnName("university").HasMaxLength(200);
            e.Property(x => x.Major).HasColumnName("major").HasMaxLength(200);
            e.HasIndex(x => x.LearnerId).IsUnique();
        });
        modelBuilder.Entity<PeopleRestrictionCategories>(e =>
        {
            e.ToTable("restriction_categories", "people");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(80);
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(200);
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(1000);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => x.Code).IsUnique();
        });
        modelBuilder.Entity<PeopleLearnerRestrictions>(e =>
        {
            e.ToTable("learner_restrictions", "people", t => { t.HasCheckConstraint("ck_learner_restrictions_1", "status IN ('pending','active','rejected','revoked')"); t.HasCheckConstraint("ck_learner_restrictions_2", "valid_until IS NULL OR valid_until > valid_from"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.LearnerId).HasColumnName("learner_id");
            e.HasOne<PeopleLearnerProfiles>().WithMany().HasForeignKey(x => x.LearnerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CategoryId).HasColumnName("category_id");
            e.HasOne<PeopleRestrictionCategories>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.RequestedBy).HasColumnName("requested_by");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.RequestedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(2000);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.Property(x => x.ValidFrom).HasColumnName("valid_from");
            e.Property(x => x.ValidUntil).HasColumnName("valid_until");
            e.HasIndex(x => new { x.LearnerId, x.Status });
        });
        modelBuilder.Entity<PeopleRestrictionDecisions>(e =>
        {
            e.ToTable("restriction_decisions", "people", t => { t.HasCheckConstraint("ck_restriction_decisions_1", "decision IN ('approved','rejected','revoked')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.RestrictionId).HasColumnName("restriction_id");
            e.HasOne<PeopleLearnerRestrictions>().WithMany().HasForeignKey(x => x.RestrictionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ReviewerId).HasColumnName("reviewer_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.ReviewerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Decision).HasColumnName("decision").HasMaxLength(24);
            e.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(2000);
        });
        modelBuilder.Entity<AcademicCourseDefinitions>(e =>
        {
            e.ToTable("course_definitions", "academic");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.EduGroupId).HasColumnName("edu_group_id");
            e.HasOne<EduGroupRef>().WithMany().HasForeignKey(x => x.EduGroupId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(80);
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(200);
            e.Property(x => x.GradingPatternId).HasColumnName("grading_pattern_id");
            e.HasOne<GradingPatternRef>().WithMany().HasForeignKey(x => x.GradingPatternId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => x.Code).IsUnique();
        });
        modelBuilder.Entity<AcademicCourses>(e =>
        {
            e.ToTable("courses", "academic", t => { t.HasCheckConstraint("ck_courses_1", "capacity > 0"); t.HasCheckConstraint("ck_courses_2", "status IN ('draft','published','confirmed','closed','cancelled')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.DefinitionId).HasColumnName("definition_id");
            e.HasOne<AcademicCourseDefinitions>().WithMany().HasForeignKey(x => x.DefinitionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.TermId).HasColumnName("term_id");
            e.HasOne<TermRef>().WithMany().HasForeignKey(x => x.TermId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(80);
            e.Property(x => x.Capacity).HasColumnName("capacity");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasIndex(x => new { x.TermId, x.Code }).IsUnique();
        });
        modelBuilder.Entity<AcademicCourseInstructors>(e =>
        {
            e.ToTable("course_instructors", "academic");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CourseId).HasColumnName("course_id");
            e.HasOne<AcademicCourses>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.InstructorId).HasColumnName("instructor_id");
            e.HasOne<PeopleInstructorProfiles>().WithMany().HasForeignKey(x => x.InstructorId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Role).HasColumnName("role").HasMaxLength(40);
            e.HasAlternateKey(x => new { x.CourseId, x.InstructorId });
        });
        modelBuilder.Entity<AcademicEnrollments>(e =>
        {
            e.ToTable("enrollments", "academic", t => { t.HasCheckConstraint("ck_enrollments_1", "status IN ('pending','registered','withdrawn','completed')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CourseId).HasColumnName("course_id");
            e.HasOne<AcademicCourses>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.LearnerId).HasColumnName("learner_id");
            e.HasOne<PeopleLearnerProfiles>().WithMany().HasForeignKey(x => x.LearnerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasAlternateKey(x => new { x.CourseId, x.LearnerId });
        });
        modelBuilder.Entity<AcademicCalendarRules>(e =>
        {
            e.ToTable("calendar_rules", "academic", t => { t.HasCheckConstraint("ck_calendar_rules_1", "session_count > 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CourseId).HasColumnName("course_id");
            e.HasOne<AcademicCourses>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.StartDate).HasColumnName("start_date");
            e.Property(x => x.SessionCount).HasColumnName("session_count");
            e.Property(x => x.IncludeFridays).HasColumnName("include_fridays");
            e.Property(x => x.Timezone).HasColumnName("timezone").HasMaxLength(80);
        });
        modelBuilder.Entity<AcademicCalendarRuleDays>(e =>
        {
            e.ToTable("calendar_rule_days", "academic", t => { t.HasCheckConstraint("ck_calendar_rule_days_1", "day_of_week BETWEEN 0 AND 6"); t.HasCheckConstraint("ck_calendar_rule_days_2", "start_minute BETWEEN 0 AND 1439"); t.HasCheckConstraint("ck_calendar_rule_days_3", "duration_minutes > 0"); t.HasCheckConstraint("ck_calendar_rule_days_4", "start_minute + duration_minutes <= 1440"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.RuleId).HasColumnName("rule_id");
            e.HasOne<AcademicCalendarRules>().WithMany().HasForeignKey(x => x.RuleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.DayOfWeek).HasColumnName("day_of_week");
            e.Property(x => x.StartMinute).HasColumnName("start_minute");
            e.Property(x => x.DurationMinutes).HasColumnName("duration_minutes");
            e.HasIndex(x => new { x.RuleId, x.DayOfWeek, x.StartMinute }).IsUnique();
        });
        modelBuilder.Entity<AcademicClassSessions>(e =>
        {
            e.ToTable("class_sessions", "academic", t => { t.HasCheckConstraint("ck_class_sessions_1", "ends_at > starts_at"); t.HasCheckConstraint("ck_class_sessions_2", "status IN ('scheduled','held','cancelled')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CourseId).HasColumnName("course_id");
            e.HasOne<AcademicCourses>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ClassroomId).HasColumnName("classroom_id");
            e.HasOne<ClassroomRef>().WithMany().HasForeignKey(x => x.ClassroomId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.InstructorId).HasColumnName("instructor_id");
            e.HasOne<PeopleInstructorProfiles>().WithMany().HasForeignKey(x => x.InstructorId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.StartsAt).HasColumnName("starts_at");
            e.Property(x => x.EndsAt).HasColumnName("ends_at");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasIndex(x => new { x.CourseId, x.StartsAt }).IsUnique();
            e.HasIndex(x => new { x.ClassroomId, x.StartsAt });
            e.HasIndex(x => new { x.InstructorId, x.StartsAt });
            e.HasOne<AcademicCourseInstructors>().WithMany().HasForeignKey(x => new { x.CourseId, x.InstructorId }).HasPrincipalKey(x => new { x.CourseId, x.InstructorId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<AcademicSessionConflicts>(e =>
        {
            e.ToTable("session_conflicts", "academic", t => { t.HasCheckConstraint("ck_session_conflicts_1", "session_id <> conflicting_session_id"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.SessionId).HasColumnName("session_id");
            e.HasOne<AcademicClassSessions>().WithMany().HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ConflictingSessionId).HasColumnName("conflicting_session_id");
            e.HasOne<AcademicClassSessions>().WithMany().HasForeignKey(x => x.ConflictingSessionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ConflictType).HasColumnName("conflict_type").HasMaxLength(40);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.Property(x => x.ResolvedBy).HasColumnName("resolved_by");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.ResolvedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(1000);
            e.HasIndex(x => new { x.SessionId, x.ConflictingSessionId, x.ConflictType }).IsUnique();
        });
        modelBuilder.Entity<AcademicInstructorAvailabilitySlots>(e =>
        {
            e.ToTable("instructor_availability_slots", "academic", t => { t.HasCheckConstraint("ck_instructor_availability_slots_1", "ends_at > starts_at"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.InstructorId).HasColumnName("instructor_id");
            e.HasOne<PeopleInstructorProfiles>().WithMany().HasForeignKey(x => x.InstructorId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.StartsAt).HasColumnName("starts_at");
            e.Property(x => x.EndsAt).HasColumnName("ends_at");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasIndex(x => new { x.InstructorId, x.CenterId, x.StartsAt }).IsUnique();
            e.HasIndex(x => new { x.InstructorId, x.EndsAt });
        });
        modelBuilder.Entity<AcademicClassroomAvailabilitySlots>(e =>
        {
            e.ToTable("classroom_availability_slots", "academic", t => { t.HasCheckConstraint("ck_classroom_availability_slots_1", "ends_at > starts_at"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.ClassroomId).HasColumnName("classroom_id");
            e.HasOne<ClassroomRef>().WithMany().HasForeignKey(x => x.ClassroomId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.StartsAt).HasColumnName("starts_at");
            e.Property(x => x.EndsAt).HasColumnName("ends_at");
            e.Property(x => x.Available).HasColumnName("available");
            e.HasIndex(x => new { x.ClassroomId, x.StartsAt }).IsUnique();
        });
        modelBuilder.Entity<AcademicRegistrationLinks>(e =>
        {
            e.ToTable("registration_links", "academic");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CourseId).HasColumnName("course_id");
            e.HasOne<AcademicCourses>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Slug).HasColumnName("slug").HasMaxLength(120);
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at");
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            e.Property(x => x.PublishedAt).HasColumnName("published_at");
            e.HasIndex(x => x.Slug).IsUnique();
        });
        modelBuilder.Entity<AcademicTermScheduleLinks>(e =>
        {
            e.ToTable("term_schedule_links", "academic");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.TermId).HasColumnName("term_id");
            e.HasOne<TermRef>().WithMany().HasForeignKey(x => x.TermId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Slug).HasColumnName("slug").HasMaxLength(120);
            e.Property(x => x.PublishedAt).HasColumnName("published_at");
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            e.HasIndex(x => x.Slug).IsUnique();
        });
        modelBuilder.Entity<EvaluationForms>(e =>
        {
            e.ToTable("forms", "evaluation");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(80);
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(200);
            e.Property(x => x.FormType).HasColumnName("form_type").HasMaxLength(40);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => x.Code).IsUnique();
        });
        modelBuilder.Entity<EvaluationFormVersions>(e =>
        {
            e.ToTable("form_versions", "evaluation", t => { t.HasCheckConstraint("ck_form_versions_1", "version_number > 0"); t.HasCheckConstraint("ck_form_versions_2", "max_score > 0"); t.HasCheckConstraint("ck_form_versions_3", "min_pass BETWEEN 0 AND max_score"); t.HasCheckConstraint("ck_form_versions_4", "status IN ('draft','published','retired')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.FormId).HasColumnName("form_id");
            e.HasOne<EvaluationForms>().WithMany().HasForeignKey(x => x.FormId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.VersionNumber).HasColumnName("version_number");
            e.Property(x => x.MaxScore).HasColumnName("max_score").HasPrecision(19, 4);
            e.Property(x => x.MinPass).HasColumnName("min_pass").HasPrecision(19, 4);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.Property(x => x.PublishedAt).HasColumnName("published_at");
            e.HasIndex(x => new { x.FormId, x.VersionNumber }).IsUnique();
        });
        modelBuilder.Entity<EvaluationQuestions>(e =>
        {
            e.ToTable("questions", "evaluation", t => { t.HasCheckConstraint("ck_questions_1", "position > 0"); t.HasCheckConstraint("ck_questions_2", "weight >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.FormVersionId).HasColumnName("form_version_id");
            e.HasOne<EvaluationFormVersions>().WithMany().HasForeignKey(x => x.FormVersionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Position).HasColumnName("position");
            e.Property(x => x.Prompt).HasColumnName("prompt").HasMaxLength(2000);
            e.Property(x => x.QuestionType).HasColumnName("question_type").HasMaxLength(40);
            e.Property(x => x.Weight).HasColumnName("weight").HasPrecision(19, 4);
            e.Property(x => x.Required).HasColumnName("required");
            e.HasIndex(x => new { x.FormVersionId, x.Position }).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.FormVersionId });
        });
        modelBuilder.Entity<EvaluationAnswerOptions>(e =>
        {
            e.ToTable("answer_options", "evaluation", t => { t.HasCheckConstraint("ck_answer_options_1", "position > 0"); t.HasCheckConstraint("ck_answer_options_2", "score >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.QuestionId).HasColumnName("question_id");
            e.HasOne<EvaluationQuestions>().WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Position).HasColumnName("position");
            e.Property(x => x.Label).HasColumnName("label").HasMaxLength(1000);
            e.Property(x => x.Score).HasColumnName("score").HasPrecision(19, 4);
            e.HasIndex(x => new { x.QuestionId, x.Position }).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.QuestionId });
        });
        modelBuilder.Entity<EvaluationInstructorEvaluationAssignments>(e =>
        {
            e.ToTable("instructor_evaluation_assignments", "evaluation", t => { t.HasCheckConstraint("ck_instructor_evaluation_assignments_1", "closes_at > opens_at"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.FormVersionId).HasColumnName("form_version_id");
            e.HasOne<EvaluationFormVersions>().WithMany().HasForeignKey(x => x.FormVersionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CourseId).HasColumnName("course_id");
            e.HasOne<AcademicCourses>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.InstructorId).HasColumnName("instructor_id");
            e.HasOne<PeopleInstructorProfiles>().WithMany().HasForeignKey(x => x.InstructorId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.AssignedBy).HasColumnName("assigned_by");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.AssignedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.OpensAt).HasColumnName("opens_at");
            e.Property(x => x.ClosesAt).HasColumnName("closes_at");
            e.HasIndex(x => new { x.FormVersionId, x.CourseId, x.InstructorId }).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.FormVersionId });
            e.HasOne<AcademicCourseInstructors>().WithMany().HasForeignKey(x => new { x.CourseId, x.InstructorId }).HasPrincipalKey(x => new { x.CourseId, x.InstructorId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<EvaluationCourseSurveyAssignments>(e =>
        {
            e.ToTable("course_survey_assignments", "evaluation", t => { t.HasCheckConstraint("ck_course_survey_assignments_1", "closes_at > opens_at"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.FormVersionId).HasColumnName("form_version_id");
            e.HasOne<EvaluationFormVersions>().WithMany().HasForeignKey(x => x.FormVersionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CourseId).HasColumnName("course_id");
            e.HasOne<AcademicCourses>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.AssignedBy).HasColumnName("assigned_by");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.AssignedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.OpensAt).HasColumnName("opens_at");
            e.Property(x => x.ClosesAt).HasColumnName("closes_at");
            e.HasIndex(x => new { x.FormVersionId, x.CourseId }).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.FormVersionId });
            e.HasAlternateKey(x => new { x.Id, x.CourseId });
        });
        modelBuilder.Entity<EvaluationSurveyResponses>(e =>
        {
            e.ToTable("survey_responses", "evaluation");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id");
            e.HasOne<EvaluationCourseSurveyAssignments>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.FormVersionId).HasColumnName("form_version_id");
            e.HasOne<EvaluationFormVersions>().WithMany().HasForeignKey(x => x.FormVersionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CourseId).HasColumnName("course_id");
            e.HasOne<AcademicCourses>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.LearnerId).HasColumnName("learner_id");
            e.HasOne<PeopleLearnerProfiles>().WithMany().HasForeignKey(x => x.LearnerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SubmittedAt).HasColumnName("submitted_at");
            e.HasIndex(x => new { x.AssignmentId, x.LearnerId }).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.FormVersionId });
            e.HasOne<EvaluationCourseSurveyAssignments>().WithMany().HasForeignKey(x => new { x.AssignmentId, x.FormVersionId }).HasPrincipalKey(x => new { x.Id, x.FormVersionId }).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<EvaluationCourseSurveyAssignments>().WithMany().HasForeignKey(x => new { x.AssignmentId, x.CourseId }).HasPrincipalKey(x => new { x.Id, x.CourseId }).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<AcademicEnrollments>().WithMany().HasForeignKey(x => new { x.CourseId, x.LearnerId }).HasPrincipalKey(x => new { x.CourseId, x.LearnerId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<EvaluationSurveyAnswers>(e =>
        {
            e.ToTable("survey_answers", "evaluation", t => { t.HasCheckConstraint("ck_survey_answers_1", "num_nonnulls(option_id,text_answer,numeric_answer) = 1"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.ResponseId).HasColumnName("response_id");
            e.HasOne<EvaluationSurveyResponses>().WithMany().HasForeignKey(x => x.ResponseId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.FormVersionId).HasColumnName("form_version_id");
            e.HasOne<EvaluationFormVersions>().WithMany().HasForeignKey(x => x.FormVersionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.QuestionId).HasColumnName("question_id");
            e.HasOne<EvaluationQuestions>().WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.OptionId).HasColumnName("option_id");
            e.Property(x => x.TextAnswer).HasColumnName("text_answer").HasMaxLength(4000);
            e.Property(x => x.NumericAnswer).HasColumnName("numeric_answer").HasPrecision(19, 4);
            e.HasIndex(x => new { x.ResponseId, x.QuestionId }).IsUnique();
            e.HasOne<EvaluationSurveyResponses>().WithMany().HasForeignKey(x => new { x.ResponseId, x.FormVersionId }).HasPrincipalKey(x => new { x.Id, x.FormVersionId }).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<EvaluationQuestions>().WithMany().HasForeignKey(x => new { x.QuestionId, x.FormVersionId }).HasPrincipalKey(x => new { x.Id, x.FormVersionId }).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<EvaluationAnswerOptions>().WithMany().HasForeignKey(x => new { x.OptionId, x.QuestionId }).HasPrincipalKey(x => new { x.Id, x.QuestionId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<EvaluationInstructorEvaluationResponses>(e =>
        {
            e.ToTable("instructor_evaluation_responses", "evaluation", t => { t.HasCheckConstraint("ck_instructor_evaluation_responses_1", "total_score IS NULL OR total_score >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id");
            e.HasOne<EvaluationInstructorEvaluationAssignments>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.FormVersionId).HasColumnName("form_version_id");
            e.HasOne<EvaluationFormVersions>().WithMany().HasForeignKey(x => x.FormVersionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.EvaluatorId).HasColumnName("evaluator_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.EvaluatorId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SubmittedAt).HasColumnName("submitted_at");
            e.Property(x => x.TotalScore).HasColumnName("total_score").HasPrecision(19, 4);
            e.HasIndex(x => new { x.AssignmentId, x.EvaluatorId }).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.FormVersionId });
            e.HasOne<EvaluationInstructorEvaluationAssignments>().WithMany().HasForeignKey(x => new { x.AssignmentId, x.FormVersionId }).HasPrincipalKey(x => new { x.Id, x.FormVersionId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<EvaluationInstructorEvaluationAnswers>(e =>
        {
            e.ToTable("instructor_evaluation_answers", "evaluation", t => { t.HasCheckConstraint("ck_instructor_evaluation_answers_1", "num_nonnulls(option_id,text_answer,numeric_answer) = 1"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.ResponseId).HasColumnName("response_id");
            e.HasOne<EvaluationInstructorEvaluationResponses>().WithMany().HasForeignKey(x => x.ResponseId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.FormVersionId).HasColumnName("form_version_id");
            e.HasOne<EvaluationFormVersions>().WithMany().HasForeignKey(x => x.FormVersionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.QuestionId).HasColumnName("question_id");
            e.HasOne<EvaluationQuestions>().WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.OptionId).HasColumnName("option_id");
            e.Property(x => x.TextAnswer).HasColumnName("text_answer").HasMaxLength(4000);
            e.Property(x => x.NumericAnswer).HasColumnName("numeric_answer").HasPrecision(19, 4);
            e.HasIndex(x => new { x.ResponseId, x.QuestionId }).IsUnique();
            e.HasOne<EvaluationInstructorEvaluationResponses>().WithMany().HasForeignKey(x => new { x.ResponseId, x.FormVersionId }).HasPrincipalKey(x => new { x.Id, x.FormVersionId }).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<EvaluationQuestions>().WithMany().HasForeignKey(x => new { x.QuestionId, x.FormVersionId }).HasPrincipalKey(x => new { x.Id, x.FormVersionId }).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<EvaluationAnswerOptions>().WithMany().HasForeignKey(x => new { x.OptionId, x.QuestionId }).HasPrincipalKey(x => new { x.Id, x.QuestionId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<FinanceDiscountPolicies>(e =>
        {
            e.ToTable("discount_policies", "finance");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(80);
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(200);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.HasIndex(x => x.Code).IsUnique();
        });
        modelBuilder.Entity<FinanceDiscountPolicyVersions>(e =>
        {
            e.ToTable("discount_policy_versions", "finance", t => { t.HasCheckConstraint("ck_discount_policy_versions_1", "version_number > 0"); t.HasCheckConstraint("ck_discount_policy_versions_2", "general_value >= 0"); t.HasCheckConstraint("ck_discount_policy_versions_3", "special_value IS NULL OR special_value >= 0"); t.HasCheckConstraint("ck_discount_policy_versions_4", "discount_type IN ('fixed','percent')"); t.HasCheckConstraint("ck_discount_policy_versions_5", "discount_type <> 'percent' OR (general_value <= 100 AND (special_value IS NULL OR special_value <= 100))"); t.HasCheckConstraint("ck_discount_policy_versions_6", "discount_type <> 'fixed' OR currency IS NOT NULL"); t.HasCheckConstraint("ck_discount_policy_versions_7", "ends_at IS NULL OR starts_at IS NULL OR ends_at > starts_at"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.PolicyId).HasColumnName("policy_id");
            e.HasOne<FinanceDiscountPolicies>().WithMany().HasForeignKey(x => x.PolicyId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.VersionNumber).HasColumnName("version_number");
            e.Property(x => x.DiscountType).HasColumnName("discount_type").HasMaxLength(24);
            e.Property(x => x.GeneralValue).HasColumnName("general_value").HasPrecision(19, 4);
            e.Property(x => x.SpecialValue).HasColumnName("special_value").HasPrecision(19, 4);
            e.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3);
            e.Property(x => x.Stackable).HasColumnName("stackable");
            e.Property(x => x.StartsAt).HasColumnName("starts_at");
            e.Property(x => x.EndsAt).HasColumnName("ends_at");
            e.HasIndex(x => new { x.PolicyId, x.VersionNumber }).IsUnique();
        });
        modelBuilder.Entity<FinanceDiscountLimits>(e =>
        {
            e.ToTable("discount_limits", "finance", t => { t.HasCheckConstraint("ck_discount_limits_1", "total_uses IS NULL OR total_uses > 0"); t.HasCheckConstraint("ck_discount_limits_2", "per_person_uses IS NULL OR per_person_uses > 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.VersionId).HasColumnName("version_id");
            e.HasOne<FinanceDiscountPolicyVersions>().WithMany().HasForeignKey(x => x.VersionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.TotalUses).HasColumnName("total_uses");
            e.Property(x => x.PerPersonUses).HasColumnName("per_person_uses");
            e.HasIndex(x => x.VersionId).IsUnique();
        });
        modelBuilder.Entity<FinanceDiscountImportBatches>(e =>
        {
            e.ToTable("discount_import_batches", "finance", t => { t.HasCheckConstraint("ck_discount_import_batches_1", "length(source_digest) = 32"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.VersionId).HasColumnName("version_id");
            e.HasOne<FinanceDiscountPolicyVersions>().WithMany().HasForeignKey(x => x.VersionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.RequestedBy).HasColumnName("requested_by");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.RequestedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SourceDigest).HasColumnName("source_digest");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasIndex(x => new { x.VersionId, x.SourceDigest }).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.VersionId });
        });
        modelBuilder.Entity<FinanceDiscountAssignments>(e =>
        {
            e.ToTable("discount_assignments", "finance");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.VersionId).HasColumnName("version_id");
            e.HasOne<FinanceDiscountPolicyVersions>().WithMany().HasForeignKey(x => x.VersionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.LearnerId).HasColumnName("learner_id");
            e.HasOne<PeopleLearnerProfiles>().WithMany().HasForeignKey(x => x.LearnerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ImportBatchId).HasColumnName("import_batch_id");
            e.HasOne<FinanceDiscountImportBatches>().WithMany().HasForeignKey(x => x.ImportBatchId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.AssignedBy).HasColumnName("assigned_by");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.AssignedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            e.HasIndex(x => new { x.VersionId, x.LearnerId }).IsUnique();
            e.HasOne<FinanceDiscountImportBatches>().WithMany().HasForeignKey(x => new { x.ImportBatchId, x.VersionId }).HasPrincipalKey(x => new { x.Id, x.VersionId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<PlanningCenterTargets>(e =>
        {
            e.ToTable("center_targets", "planning", t => { t.HasCheckConstraint("ck_center_targets_1", "year > 0"); t.HasCheckConstraint("ck_center_targets_2", "target_total >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Year).HasColumnName("year");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(200);
            e.Property(x => x.TargetTotal).HasColumnName("target_total");
            e.Property(x => x.StudentGrowthPct).HasColumnName("student_growth_pct").HasPrecision(19, 4);
            e.Property(x => x.IncomeGrowthPct).HasColumnName("income_growth_pct").HasPrecision(19, 4);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasIndex(x => new { x.CenterId, x.Year, x.Name }).IsUnique();
        });
        modelBuilder.Entity<PlanningTargetBreakdowns>(e =>
        {
            e.ToTable("target_breakdowns", "planning", t => { t.HasCheckConstraint("ck_target_breakdowns_1", "target_count >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.TargetId).HasColumnName("target_id");
            e.HasOne<PlanningCenterTargets>().WithMany().HasForeignKey(x => x.TargetId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.EducationType).HasColumnName("education_type").HasMaxLength(40);
            e.Property(x => x.ContractType).HasColumnName("contract_type").HasMaxLength(40);
            e.Property(x => x.DeliveryType).HasColumnName("delivery_type").HasMaxLength(40);
            e.Property(x => x.TargetCount).HasColumnName("target_count");
            e.HasIndex(x => new { x.TargetId, x.EducationType, x.ContractType, x.DeliveryType }).IsUnique();
        });
        modelBuilder.Entity<InventoryCenterStock>(e =>
        {
            e.ToTable("center_stock", "inventory", t => { t.HasCheckConstraint("ck_center_stock_1", "on_hand >= 0"); t.HasCheckConstraint("ck_center_stock_2", "reserved >= 0"); t.HasCheckConstraint("ck_center_stock_3", "reserved <= on_hand"); t.HasCheckConstraint("ck_center_stock_4", "reorder_level >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BookId).HasColumnName("book_id");
            e.HasOne<BookRef>().WithMany().HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.OnHand).HasColumnName("on_hand");
            e.Property(x => x.Reserved).HasColumnName("reserved");
            e.Property(x => x.ReorderLevel).HasColumnName("reorder_level");
            e.Property(x => x.Version).HasColumnName("version").IsConcurrencyToken();
            e.HasIndex(x => new { x.CenterId, x.BookId }).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.CenterId, x.BookId });
        });
        modelBuilder.Entity<InventoryBookRequests>(e =>
        {
            e.ToTable("book_requests", "inventory", t => { t.HasCheckConstraint("ck_book_requests_1", "status IN ('draft','submitted','approved','rejected','fulfilled','cancelled')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.RequestedBy).HasColumnName("requested_by");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.RequestedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Note).HasColumnName("note").HasMaxLength(2000);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasAlternateKey(x => new { x.Id, x.CenterId });
            e.HasIndex(x => new { x.CenterId, x.Status });
        });
        modelBuilder.Entity<InventoryRequestLines>(e =>
        {
            e.ToTable("request_lines", "inventory", t => { t.HasCheckConstraint("ck_request_lines_1", "quantity > 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.RequestId).HasColumnName("request_id");
            e.HasOne<InventoryBookRequests>().WithMany().HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BookId).HasColumnName("book_id");
            e.HasOne<BookRef>().WithMany().HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Quantity).HasColumnName("quantity");
            e.HasIndex(x => new { x.RequestId, x.BookId }).IsUnique();
        });
        modelBuilder.Entity<InventoryApprovalDecisions>(e =>
        {
            e.ToTable("approval_decisions", "inventory", t => { t.HasCheckConstraint("ck_approval_decisions_1", "decision IN ('approved','rejected','returned')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.RequestId).HasColumnName("request_id");
            e.HasOne<InventoryBookRequests>().WithMany().HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ReviewerId).HasColumnName("reviewer_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.ReviewerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Decision).HasColumnName("decision").HasMaxLength(24);
            e.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(1000);
        });
        modelBuilder.Entity<InventoryAllocations>(e =>
        {
            e.ToTable("allocations", "inventory", t => { t.HasCheckConstraint("ck_allocations_1", "status IN ('pending','posted','cancelled')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.RequestId).HasColumnName("request_id");
            e.HasOne<InventoryBookRequests>().WithMany().HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.AllocatedBy).HasColumnName("allocated_by");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.AllocatedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.AllocationDate).HasColumnName("allocation_date");
            e.Property(x => x.OperationKey).HasColumnName("operation_key");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasIndex(x => x.OperationKey).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.CenterId });
            e.HasOne<InventoryBookRequests>().WithMany().HasForeignKey(x => new { x.RequestId, x.CenterId }).HasPrincipalKey(x => new { x.Id, x.CenterId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<InventoryAllocationLines>(e =>
        {
            e.ToTable("allocation_lines", "inventory", t => { t.HasCheckConstraint("ck_allocation_lines_1", "quantity > 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.AllocationId).HasColumnName("allocation_id");
            e.HasOne<InventoryAllocations>().WithMany().HasForeignKey(x => x.AllocationId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BookId).HasColumnName("book_id");
            e.HasOne<BookRef>().WithMany().HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.StockId).HasColumnName("stock_id");
            e.Property(x => x.Quantity).HasColumnName("quantity");
            e.HasIndex(x => new { x.AllocationId, x.BookId }).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.StockId });
            e.HasOne<InventoryAllocations>().WithMany().HasForeignKey(x => new { x.AllocationId, x.CenterId }).HasPrincipalKey(x => new { x.Id, x.CenterId }).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<InventoryCenterStock>().WithMany().HasForeignKey(x => new { x.StockId, x.CenterId, x.BookId }).HasPrincipalKey(x => new { x.Id, x.CenterId, x.BookId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<InventorySales>(e =>
        {
            e.ToTable("sales", "inventory", t => { t.HasCheckConstraint("ck_sales_1", "status IN ('pending','paid','cancelled','amended')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BuyerPersonId).HasColumnName("buyer_person_id");
            e.HasOne<PeoplePersons>().WithMany().HasForeignKey(x => x.BuyerPersonId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SellerId).HasColumnName("seller_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.SellerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SaleNumber).HasColumnName("sale_number").HasMaxLength(80);
            e.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.Property(x => x.OperationKey).HasColumnName("operation_key");
            e.Property(x => x.CompletedAt).HasColumnName("completed_at");
            e.HasIndex(x => new { x.CenterId, x.SaleNumber }).IsUnique();
            e.HasIndex(x => x.OperationKey).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.CenterId });
            e.HasAlternateKey(x => new { x.Id, x.Currency });
            e.HasIndex(x => new { x.CenterId, x.CreatedAtUtc });
        });
        modelBuilder.Entity<InventorySaleLines>(e =>
        {
            e.ToTable("sale_lines", "inventory", t => { t.HasCheckConstraint("ck_sale_lines_1", "quantity > 0"); t.HasCheckConstraint("ck_sale_lines_2", "unit_price >= 0"); t.HasCheckConstraint("ck_sale_lines_3", "discount_amount >= 0"); t.HasCheckConstraint("ck_sale_lines_4", "discount_amount <= unit_price * quantity"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.SaleId).HasColumnName("sale_id");
            e.HasOne<InventorySales>().WithMany().HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CenterId).HasColumnName("center_id");
            e.HasOne<CenterRef>().WithMany().HasForeignKey(x => x.CenterId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BookId).HasColumnName("book_id");
            e.HasOne<BookRef>().WithMany().HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.StockId).HasColumnName("stock_id");
            e.Property(x => x.Quantity).HasColumnName("quantity");
            e.Property(x => x.UnitPrice).HasColumnName("unit_price").HasPrecision(19, 4);
            e.Property(x => x.DiscountAmount).HasColumnName("discount_amount").HasPrecision(19, 4);
            e.HasIndex(x => new { x.SaleId, x.BookId }).IsUnique();
            e.HasAlternateKey(x => new { x.Id, x.StockId });
            e.HasOne<InventorySales>().WithMany().HasForeignKey(x => new { x.SaleId, x.CenterId }).HasPrincipalKey(x => new { x.Id, x.CenterId }).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<InventoryCenterStock>().WithMany().HasForeignKey(x => new { x.StockId, x.CenterId, x.BookId }).HasPrincipalKey(x => new { x.Id, x.CenterId, x.BookId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<InventoryReservations>(e =>
        {
            e.ToTable("reservations", "inventory", t => { t.HasCheckConstraint("ck_reservations_1", "quantity > 0"); t.HasCheckConstraint("ck_reservations_2", "expires_at > created_at_utc"); t.HasCheckConstraint("ck_reservations_3", "status IN ('reserved','released','consumed','expired')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.SaleLineId).HasColumnName("sale_line_id");
            e.HasOne<InventorySaleLines>().WithMany().HasForeignKey(x => x.SaleLineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.StockId).HasColumnName("stock_id");
            e.Property(x => x.Quantity).HasColumnName("quantity");
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasIndex(x => x.SaleLineId).IsUnique();
            e.HasIndex(x => new { x.StockId, x.Status });
            e.HasOne<InventorySaleLines>().WithMany().HasForeignKey(x => new { x.SaleLineId, x.StockId }).HasPrincipalKey(x => new { x.Id, x.StockId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<FinancePaymentIntents>(e =>
        {
            e.ToTable("payment_intents", "finance", t => { t.HasCheckConstraint("ck_payment_intents_1", "amount > 0"); t.HasCheckConstraint("ck_payment_intents_2", "status IN ('pending','confirmed','failed','cancelled')"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.SaleId).HasColumnName("sale_id");
            e.HasOne<InventorySales>().WithMany().HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Provider).HasColumnName("provider").HasMaxLength(80);
            e.Property(x => x.Method).HasColumnName("method").HasMaxLength(40);
            e.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3);
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(19, 4);
            e.Property(x => x.OperationKey).HasColumnName("operation_key");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.HasIndex(x => x.OperationKey).IsUnique();
            e.HasOne<InventorySales>().WithMany().HasForeignKey(x => new { x.SaleId, x.Currency }).HasPrincipalKey(x => new { x.Id, x.Currency }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<FinancePaymentEvents>(e =>
        {
            e.ToTable("payment_events", "finance", t => { t.HasCheckConstraint("ck_payment_events_1", "amount IS NULL OR amount >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.IntentId).HasColumnName("intent_id");
            e.HasOne<FinancePaymentIntents>().WithMany().HasForeignKey(x => x.IntentId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Provider).HasColumnName("provider").HasMaxLength(80);
            e.Property(x => x.ExternalEventId).HasColumnName("external_event_id").HasMaxLength(200);
            e.Property(x => x.EventType).HasColumnName("event_type").HasMaxLength(40);
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(19, 4);
            e.Property(x => x.VerifiedAt).HasColumnName("verified_at");
            e.HasIndex(x => new { x.Provider, x.ExternalEventId }).IsUnique();
        });
        modelBuilder.Entity<FinanceRedemptionEvents>(e =>
        {
            e.ToTable("redemption_events", "finance", t => { t.HasCheckConstraint("ck_redemption_events_1", "amount >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.AssignmentId).HasColumnName("assignment_id");
            e.HasOne<FinanceDiscountAssignments>().WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SaleId).HasColumnName("sale_id");
            e.HasOne<InventorySales>().WithMany().HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(19, 4);
            e.Property(x => x.OperationKey).HasColumnName("operation_key");
            e.HasIndex(x => x.OperationKey).IsUnique();
            e.HasIndex(x => new { x.AssignmentId, x.SaleId }).IsUnique();
        });
        modelBuilder.Entity<InventoryAmendments>(e =>
        {
            e.ToTable("amendments", "inventory");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.SaleId).HasColumnName("sale_id");
            e.HasOne<InventorySales>().WithMany().HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.RequestedBy).HasColumnName("requested_by");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.RequestedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ApprovedBy).HasColumnName("approved_by");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.ApprovedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(2000);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.Property(x => x.OperationKey).HasColumnName("operation_key");
            e.HasIndex(x => x.OperationKey).IsUnique();
        });
        modelBuilder.Entity<InventoryStockMovements>(e =>
        {
            e.ToTable("stock_movements", "inventory", t => { t.HasCheckConstraint("ck_stock_movements_1", "quantity_delta <> 0"); t.HasCheckConstraint("ck_stock_movements_2", "num_nonnulls(allocation_line_id,sale_line_id,amendment_id) <= 1"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.StockId).HasColumnName("stock_id");
            e.HasOne<InventoryCenterStock>().WithMany().HasForeignKey(x => x.StockId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.QuantityDelta).HasColumnName("quantity_delta");
            e.Property(x => x.MovementType).HasColumnName("movement_type").HasMaxLength(32);
            e.Property(x => x.OperationKey).HasColumnName("operation_key");
            e.Property(x => x.ActorId).HasColumnName("actor_id");
            e.HasOne<IdentityAccounts>().WithMany().HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.AllocationLineId).HasColumnName("allocation_line_id");
            e.HasOne<InventoryAllocationLines>().WithMany().HasForeignKey(x => x.AllocationLineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SaleLineId).HasColumnName("sale_line_id");
            e.HasOne<InventorySaleLines>().WithMany().HasForeignKey(x => x.SaleLineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.AmendmentId).HasColumnName("amendment_id");
            e.HasOne<InventoryAmendments>().WithMany().HasForeignKey(x => x.AmendmentId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.OperationKey).IsUnique();
            e.HasIndex(x => new { x.StockId, x.CreatedAtUtc });
            e.HasOne<InventoryAllocationLines>().WithMany().HasForeignKey(x => new { x.AllocationLineId, x.StockId }).HasPrincipalKey(x => new { x.Id, x.StockId }).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<InventorySaleLines>().WithMany().HasForeignKey(x => new { x.SaleLineId, x.StockId }).HasPrincipalKey(x => new { x.Id, x.StockId }).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<IntegrationOutboxMessages>(e =>
        {
            e.ToTable("outbox_messages", "integration", t => { t.HasCheckConstraint("ck_outbox_messages_1", "attempts >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.EventType).HasColumnName("event_type").HasMaxLength(150);
            e.Property(x => x.AggregateId).HasColumnName("aggregate_id");
            e.Property(x => x.Payload).HasColumnName("payload").HasMaxLength(16000);
            e.Property(x => x.OccurredAt).HasColumnName("occurred_at");
            e.Property(x => x.AvailableAt).HasColumnName("available_at");
            e.Property(x => x.PublishedAt).HasColumnName("published_at");
            e.Property(x => x.Attempts).HasColumnName("attempts");
            e.Property(x => x.LastErrorCode).HasColumnName("last_error_code").HasMaxLength(100);
            e.HasIndex(x => new { x.PublishedAt, x.AvailableAt });
        });
        modelBuilder.Entity<IntegrationInboxMessages>(e =>
        {
            e.ToTable("inbox_messages", "integration");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.Consumer).HasColumnName("consumer").HasMaxLength(120);
            e.Property(x => x.MessageId).HasColumnName("message_id");
            e.Property(x => x.ProcessedAt).HasColumnName("processed_at");
            e.HasIndex(x => new { x.Consumer, x.MessageId }).IsUnique();
        });
        modelBuilder.Entity<IntegrationIdempotencyRecords>(e =>
        {
            e.ToTable("idempotency_records", "integration", t => { t.HasCheckConstraint("ck_idempotency_records_1", "length(request_digest) = 32"); t.HasCheckConstraint("ck_idempotency_records_2", "expires_at > created_at_utc"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.Scope).HasColumnName("scope").HasMaxLength(150);
            e.Property(x => x.RequestKey).HasColumnName("request_key").HasMaxLength(150);
            e.Property(x => x.RequestDigest).HasColumnName("request_digest");
            e.Property(x => x.ResourceId).HasColumnName("resource_id");
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at");
            e.HasIndex(x => new { x.Scope, x.RequestKey }).IsUnique();
        });
        modelBuilder.Entity<IntegrationNotificationJobs>(e =>
        {
            e.ToTable("notification_jobs", "integration", t => { t.HasCheckConstraint("ck_notification_jobs_1", "attempts >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.RecipientPersonId).HasColumnName("recipient_person_id");
            e.HasOne<PeoplePersons>().WithMany().HasForeignKey(x => x.RecipientPersonId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Channel).HasColumnName("channel").HasMaxLength(30);
            e.Property(x => x.TemplateCode).HasColumnName("template_code").HasMaxLength(100);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.Property(x => x.OperationKey).HasColumnName("operation_key");
            e.Property(x => x.AvailableAt).HasColumnName("available_at");
            e.Property(x => x.SentAt).HasColumnName("sent_at");
            e.Property(x => x.Attempts).HasColumnName("attempts");
            e.HasIndex(x => x.OperationKey).IsUnique();
            e.HasIndex(x => new { x.Status, x.AvailableAt });
        });
        modelBuilder.Entity<IntegrationExternalSyncJobs>(e =>
        {
            e.ToTable("external_sync_jobs", "integration", t => { t.HasCheckConstraint("ck_external_sync_jobs_1", "attempts >= 0"); });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.Provider).HasColumnName("provider").HasMaxLength(80);
            e.Property(x => x.EntityType).HasColumnName("entity_type").HasMaxLength(100);
            e.Property(x => x.EntityId).HasColumnName("entity_id");
            e.Property(x => x.OperationKey).HasColumnName("operation_key");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            e.Property(x => x.Attempts).HasColumnName("attempts");
            e.Property(x => x.NextAttemptAt).HasColumnName("next_attempt_at");
            e.Property(x => x.ExternalReference).HasColumnName("external_reference").HasMaxLength(200);
            e.HasIndex(x => x.OperationKey).IsUnique();
            e.HasIndex(x => new { x.Status, x.NextAttemptAt });
        });
    }
}
