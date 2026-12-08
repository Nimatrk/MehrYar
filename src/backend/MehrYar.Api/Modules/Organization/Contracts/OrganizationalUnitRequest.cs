namespace MehrYar.Api.Modules.Organization.Contracts;
public sealed class OrganizationalUnitRequest
{
    public string? Name { get; init; }
    public string? HeadName { get; init; }
    public string? EconomicId { get; init; }
    public string? Phone { get; init; }
    public string? Fax { get; init; }
    public string? PostalCode { get; init; }
    public string? Email { get; init; }
    public string? Website { get; init; }
    public string? SocialLinks { get; init; }
    public string? Address { get; init; }
}
