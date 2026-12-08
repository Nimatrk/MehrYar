namespace MehrYar.Api.Modules.Organization.Domain;
public sealed class Center
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UnitId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ManagerName { get; set; } = string.Empty;
    public string ManagerPhone { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Fax { get; set; }
    public string? Email { get; set; }
    public string? SocialLinks { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Version => ((UpdatedAtUtc ?? CreatedAtUtc).UtcTicks / 10).ToString(System.Globalization.CultureInfo.InvariantCulture);
    public DateTimeOffset? UpdatedAtUtc { get; set; }
}
