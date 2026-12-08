namespace MehrYar.Api.Modules.Organization.Domain;
public sealed class Building
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CenterId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Ownership { get; set; } = string.Empty;
    public string? OwnershipNotes { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string? PostalCode { get; set; }
    public string? StreetNumber { get; set; }
    public string? MapCoordinates { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Version => ((UpdatedAtUtc ?? CreatedAtUtc).UtcTicks / 10).ToString(System.Globalization.CultureInfo.InvariantCulture);
    public DateTimeOffset? UpdatedAtUtc { get; set; }
}
