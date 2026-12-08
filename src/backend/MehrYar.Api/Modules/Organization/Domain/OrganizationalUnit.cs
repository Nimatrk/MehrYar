namespace MehrYar.Api.Modules.Organization.Domain;
public sealed class OrganizationalUnit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string HeadName { get; set; } = string.Empty;
    public string EconomicId { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Fax { get; set; }
    public string? PostalCode { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? SocialLinks { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Version => ((UpdatedAtUtc ?? CreatedAtUtc).UtcTicks / 10).ToString(System.Globalization.CultureInfo.InvariantCulture);
    public DateTimeOffset? UpdatedAtUtc { get; set; }
}
