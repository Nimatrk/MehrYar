using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace MehrYar.Api.Modules.Audit;

public sealed class AuditEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Actor { get; set; } = "";
    public string EntityType { get; set; } = "";
    public Guid EntityId { get; set; }
    public string Operation { get; set; } = "";
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string RequestId { get; set; } = "";
    public static void Configure(ModelBuilder model, bool ownsTable)
    {
        var e = model.Entity<AuditEvent>();
        if (ownsTable) e.ToTable("events", "audit"); else e.ToTable("events", "audit", t => t.ExcludeFromMigrations());
        e.HasKey(x => x.Id); e.Property(x => x.Actor).HasMaxLength(100); e.Property(x => x.EntityType).HasMaxLength(100);
        e.Property(x => x.Operation).HasMaxLength(20); e.Property(x => x.RequestId).HasMaxLength(100); e.HasIndex(x => new { x.EntityType, x.EntityId, x.OccurredAtUtc });
    }
}
// Successful business mutation and audit record commit together. No sensitive field values logged.
public sealed class AuditTrail(IHttpContextAccessor accessor) : SaveChangesInterceptor
{
    private void Capture(DbContext? db)
    {
        if (db is null) return;
        var entries = db.ChangeTracker.Entries().Where(e => e.Entity is not AuditEvent && e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted).ToArray();
        if (entries.Length == 0) return;
        var ctx = accessor.HttpContext;
        var actor = ctx?.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("Authenticated actor required for business changes.");
        foreach (var e in entries)
        {
            if (e.Property("Id").CurrentValue is not Guid id) throw new InvalidOperationException("Expected business entity GUID.");
            var operation = e.State.ToString();
            if (e.State == EntityState.Modified && e.Metadata.FindProperty("IsArchived") is not null && e.Property("IsArchived").CurrentValue is true) operation = "Archive";
            if (e.State == EntityState.Modified && e.Metadata.FindProperty("IsActive") is not null && e.Property("IsActive").CurrentValue is false) operation = "Deactivate";
            db.Set<AuditEvent>().Add(new AuditEvent { Actor = actor, EntityType = e.Metadata.ClrType.Name, EntityId = id, Operation = operation, RequestId = ctx!.TraceIdentifier });
        }
    }
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result) { Capture(eventData.Context); return result; }
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default) { Capture(eventData.Context); return ValueTask.FromResult(result); }
}
