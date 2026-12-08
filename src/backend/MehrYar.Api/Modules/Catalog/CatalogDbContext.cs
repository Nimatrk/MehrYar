using MehrYar.Api.Modules.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace MehrYar.Api.Modules.Catalog;

// Non-owning FK target; OrganizationDbContext owns the complete Center mapping.
internal sealed class CatalogCenterReference { public Guid Id { get; set; } }

public interface ICatalogRow
{
    Guid Id { get; set; }
    string Section { get; set; }
    bool IsArchived { get; set; }
    DateTimeOffset CreatedAtUtc { get; set; }
    DateTimeOffset? UpdatedAtUtc { get; set; }
    Guid Version { get; set; }
}

public sealed class EduGroups : ICatalogRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Section { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public sealed class Terms : ICatalogRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Section { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
    public Guid TCenter { get; set; }
    public string TYear { get; set; } = string.Empty;
    public string TSeason { get; set; } = string.Empty;
    public string TName { get; set; } = string.Empty;
    public string? TLock { get; set; }
    public bool Visible { get; set; }
    public bool Hidden { get; set; }
    public int TermCode { get; set; }
}

public sealed class EducationDefs : ICatalogRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Section { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? Desc { get; set; }
}

public sealed class GradingPatterns : ICatalogRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Section { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
    public string GpTitle { get; set; } = string.Empty;
    public decimal GpMax { get; set; }
    public decimal GpPass { get; set; }
    public string Method { get; set; } = string.Empty;
    public string? Inputs { get; set; }
}

public sealed class JobDefs : ICatalogRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Section { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? Desc { get; set; }
}

public sealed class AcquaintanceDefs : ICatalogRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Section { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
}

public sealed class EmploymentInsurance : ICatalogRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Section { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
    public string DictName { get; set; } = string.Empty;
    public string? DictDesc { get; set; }
}

public sealed class CertificateTypes : ICatalogRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Section { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
}

public sealed class ObjectionDefs : ICatalogRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Section { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
}

public sealed class BooksList : ICatalogRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Section { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public Guid? Group { get; set; }
    public string FaName { get; set; } = string.Empty;
    public string? EnName { get; set; }
    public string? Type { get; set; }
    public decimal BuyPrice { get; set; }
    public decimal SellPrice { get; set; }
}

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("catalog");
        AuditEvent.Configure(modelBuilder, false);
        modelBuilder.HasSequence<int>("term_code_seq", "catalog").StartsAt(10000).HasMin(10000).HasMax(99999);
        // External table belongs to OrganizationDbContext; never migrate it here.
        modelBuilder.Entity<CatalogCenterReference>(e => { e.ToTable("centers", "organization", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); });
        {
        var e = modelBuilder.Entity<EduGroups>();
        e.ToTable("edu_groups", "catalog");
        ConfigureBase(e);
        e.Property(x => x.Code).HasColumnName("code").HasMaxLength(1000);
        e.Property(x => x.Name).HasColumnName("name").HasMaxLength(1000);
        e.HasIndex(x => x.Code).IsUnique();
        }
        {
        var e = modelBuilder.Entity<Terms>();
        e.ToTable("terms", "catalog", t => { t.HasCheckConstraint("ck_terms_code_range", "term_code BETWEEN 10000 AND 99999"); });
        ConfigureBase(e);
        e.Property(x => x.TCenter).HasColumnName("tcenter");
        e.HasOne<CatalogCenterReference>().WithMany().HasForeignKey(x => x.TCenter).OnDelete(DeleteBehavior.Restrict);
        e.Property(x => x.TYear).HasColumnName("tyear").HasMaxLength(1000);
        e.Property(x => x.TSeason).HasColumnName("tseason").HasMaxLength(1000);
        e.Property(x => x.TName).HasColumnName("tname").HasMaxLength(1000);
        e.Property(x => x.TLock).HasColumnName("tlock").HasMaxLength(1000);
        e.Property(x => x.Visible).HasColumnName("visible");
        e.Property(x => x.Hidden).HasColumnName("hidden");
        e.Property(x => x.TermCode).HasColumnName("term_code").HasDefaultValueSql("nextval('catalog.term_code_seq')");
        e.HasIndex(x => x.TermCode).IsUnique();
        e.HasIndex(x => new { x.TCenter, x.TYear, x.TSeason, x.TName }).IsUnique();
        }
        {
        var e = modelBuilder.Entity<EducationDefs>();
        e.ToTable("education_defs", "catalog");
        ConfigureBase(e);
        e.Property(x => x.Name).HasColumnName("name").HasMaxLength(1000);
        e.Property(x => x.Desc).HasColumnName("desc").HasMaxLength(1000);
        e.HasIndex(x => new { x.Section, x.Name }).IsUnique();
        }
        {
        var e = modelBuilder.Entity<GradingPatterns>();
        e.ToTable("grading_patterns", "catalog", t => { t.HasCheckConstraint("ck_grading_patterns_gpmax_nonnegative", "gpmax >= 0"); t.HasCheckConstraint("ck_grading_patterns_gppass_nonnegative", "gppass >= 0"); t.HasCheckConstraint("ck_grading_patterns_pass_range", "gppass <= gpmax AND gpmax > 0"); });
        ConfigureBase(e);
        e.Property(x => x.GpTitle).HasColumnName("gptitle").HasMaxLength(1000);
        e.Property(x => x.GpMax).HasColumnName("gpmax").HasPrecision(18, 2);
        e.Property(x => x.GpPass).HasColumnName("gppass").HasPrecision(18, 2);
        e.Property(x => x.Method).HasColumnName("method").HasMaxLength(1000);
        e.Property(x => x.Inputs).HasColumnName("inputs").HasMaxLength(1000);
        }
        {
        var e = modelBuilder.Entity<JobDefs>();
        e.ToTable("job_defs", "catalog");
        ConfigureBase(e);
        e.Property(x => x.Name).HasColumnName("name").HasMaxLength(1000);
        e.Property(x => x.Desc).HasColumnName("desc").HasMaxLength(1000);
        e.HasIndex(x => new { x.Section, x.Name }).IsUnique();
        }
        {
        var e = modelBuilder.Entity<AcquaintanceDefs>();
        e.ToTable("acquaintance_defs", "catalog");
        ConfigureBase(e);
        e.Property(x => x.Name).HasColumnName("name").HasMaxLength(1000);
        e.HasIndex(x => new { x.Section, x.Name }).IsUnique();
        }
        {
        var e = modelBuilder.Entity<EmploymentInsurance>();
        e.ToTable("employment_insurance", "catalog");
        ConfigureBase(e);
        e.Property(x => x.DictName).HasColumnName("dictname").HasMaxLength(1000);
        e.Property(x => x.DictDesc).HasColumnName("dictdesc").HasMaxLength(1000);
        e.HasIndex(x => new { x.Section, x.DictName }).IsUnique();
        }
        {
        var e = modelBuilder.Entity<CertificateTypes>();
        e.ToTable("certificate_types", "catalog");
        ConfigureBase(e);
        e.Property(x => x.Name).HasColumnName("name").HasMaxLength(1000);
        e.Property(x => x.Code).HasColumnName("code").HasMaxLength(1000);
        e.HasIndex(x => new { x.Section, x.Name }).IsUnique();
        }
        {
        var e = modelBuilder.Entity<ObjectionDefs>();
        e.ToTable("objection_defs", "catalog");
        ConfigureBase(e);
        e.Property(x => x.Name).HasColumnName("name").HasMaxLength(1000);
        e.HasIndex(x => new { x.Section, x.Name }).IsUnique();
        }
        {
        var e = modelBuilder.Entity<BooksList>();
        e.ToTable("books_list", "catalog", t => { t.HasCheckConstraint("ck_books_list_buyprice_nonnegative", "buyprice >= 0"); t.HasCheckConstraint("ck_books_list_sellprice_nonnegative", "sellprice >= 0"); });
        ConfigureBase(e);
        e.Property(x => x.Code).HasColumnName("code").HasMaxLength(1000);
        e.Property(x => x.Group).HasColumnName("group");
        e.HasOne<EduGroups>().WithMany().HasForeignKey(x => x.Group).OnDelete(DeleteBehavior.Restrict);
        e.Property(x => x.FaName).HasColumnName("faname").HasMaxLength(1000);
        e.Property(x => x.EnName).HasColumnName("enname").HasMaxLength(1000);
        e.Property(x => x.Type).HasColumnName("type").HasMaxLength(1000);
        e.Property(x => x.BuyPrice).HasColumnName("buyprice").HasPrecision(18, 2);
        e.Property(x => x.SellPrice).HasColumnName("sellprice").HasPrecision(18, 2);
        e.HasIndex(x => x.Code).IsUnique();
        }
    }
    private static void ConfigureBase<T>(EntityTypeBuilder<T> e) where T : class, ICatalogRow
    {
        e.HasKey("Id");
        e.Property<Guid>("Id").HasColumnName("id");
        e.Property<string>("Section").HasColumnName("section").HasMaxLength(100).IsRequired();
        e.Property<bool>("IsArchived").HasColumnName("is_archived");
        e.Property<DateTimeOffset>("CreatedAtUtc").HasColumnName("created_at_utc");
        e.Property<DateTimeOffset?>("UpdatedAtUtc").HasColumnName("updated_at_utc");
        e.Property<Guid>("Version").HasColumnName("version").IsConcurrencyToken();
    }
}
