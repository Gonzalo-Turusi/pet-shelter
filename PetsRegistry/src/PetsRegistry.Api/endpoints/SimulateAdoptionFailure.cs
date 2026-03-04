using PetsRegistry.Application;

namespace PetsRegistry.Api.Endpoints;

public static class SimulateAdoptionFailure
{
    public static void MapSimulateAdoptionFailure(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/animals/test/simulate-adoption-failure", (SimulateAdoptionFailureRequest request, IAdoptionFailureSimulator simulator) =>
        {
            simulator.SetFailNext(request.FailCount);
            return Results.Ok(new { message = $"Next {request.FailCount} AdoptionCompleted message(s) will fail (for testing retries/rollback)." });
        }).WithTags("Test").ExcludeFromDescription();
    }
}

public record SimulateAdoptionFailureRequest(int FailCount);
