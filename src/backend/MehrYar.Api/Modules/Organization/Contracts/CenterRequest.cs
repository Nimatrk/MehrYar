namespace MehrYar.Api.Modules.Organization.Contracts;
public sealed class CenterRequest
{
    public Guid UnitId { get; init; }
    public string? Name { get; init; }
    public string? ManagerName { get; init; }
    public string? ManagerPhone { get; init; }
    public string? Phone { get; init; }
    public string? Fax { get; init; }
    public string? Email { get; init; }
    public string? SocialLinks { get; init; }
    public string? Address { get; init; }
}
