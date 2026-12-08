using MehrYar.Api.Modules.Organization.Persistence;
namespace MehrYar.Api.Modules.Organization.Endpoints;

public static class OrganizationEndpoints
{
    // Serializes writes in the supported single-operator, single-replica API process. Not a distributed lock.
    internal static readonly SemaphoreSlim WriteGate = new(1, 1);

    public static IEndpointRouteBuilder MapOrganizationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapOrganizationalUnitEndpoints();
        app.MapCenterEndpoints();
        app.MapBuildingEndpoints();
        app.MapClassroomEndpoints();
        return app;
    }
}
