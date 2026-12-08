namespace MehrYar.Api.Modules.Organization.Contracts;
public sealed class BuildingRequest
{
    public Guid CenterId { get; init; }
    public string? Name { get; init; }
    public string? Ownership { get; init; }
    public string? OwnershipNotes { get; init; }
    public string? Phone { get; init; }
    public string? Fax { get; init; }
    public string? PostalCode { get; init; }
    public string? StreetNumber { get; init; }
    public string? MapCoordinates { get; init; }
    public string? Address { get; init; }
}
