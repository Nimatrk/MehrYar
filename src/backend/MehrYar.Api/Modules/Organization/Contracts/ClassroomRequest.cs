namespace MehrYar.Api.Modules.Organization.Contracts;
public sealed class ClassroomRequest
{
    public Guid BuildingId { get; init; }
    public string? Name { get; init; }
    public string? ClassroomType { get; init; }
    public int? Floor { get; init; }
    public int? Capacity { get; init; }
    public int? ExtraSeats { get; init; }
    public string? BoardType { get; init; }
    public string? BoardSize { get; init; }
    public string? Projector { get; init; }
    public string? Cooling { get; init; }
    public string? Heating { get; init; }
    public int? TvCount { get; init; }
    public int? TvInches { get; init; }
    public int? ComputerCount { get; init; }
    public string? ComputerSpecs { get; init; }
    public int? ConferenceCapacity { get; init; }
    public string? EquipmentNotes { get; init; }
    public string? AvailabilityNotes { get; init; }
}
