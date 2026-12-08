namespace MehrYar.Api.Modules.Organization.Domain;
public sealed class Classroom
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BuildingId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ClassroomType { get; set; } = string.Empty;
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public int? ExtraSeats { get; set; }
    public string? BoardType { get; set; }
    public string? BoardSize { get; set; }
    public string? Projector { get; set; }
    public string? Cooling { get; set; }
    public string? Heating { get; set; }
    public int? TvCount { get; set; }
    public int? TvInches { get; set; }
    public int? ComputerCount { get; set; }
    public string? ComputerSpecs { get; set; }
    public int? ConferenceCapacity { get; set; }
    public string? EquipmentNotes { get; set; }
    public string? AvailabilityNotes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Version => ((UpdatedAtUtc ?? CreatedAtUtc).UtcTicks / 10).ToString(System.Globalization.CultureInfo.InvariantCulture);
    public DateTimeOffset? UpdatedAtUtc { get; set; }
}
