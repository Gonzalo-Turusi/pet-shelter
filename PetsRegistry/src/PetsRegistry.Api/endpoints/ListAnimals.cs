using Microsoft.AspNetCore.Routing;
using PetsRegistry.Application;

namespace PetsRegistry.Api.Endpoints;

public static class ListAnimals
{
    public static IEndpointRouteBuilder MapListAnimals(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/animals", async (
            AnimalService service,
            string? statusType,
            string? species,
            string? currentOwnerId,
            int skip = 0,
            int take = 20,
            CancellationToken ct = default) =>
        {
            Guid? ownerId = null;
            if (!string.IsNullOrEmpty(currentOwnerId) && Guid.TryParse(currentOwnerId, out var parsed))
                ownerId = parsed;
            var filter = new AnimalFilter(statusType, species, ownerId);
            var result = await service.ListAsync(filter, skip, Math.Min(take, 100), ct);
            return Results.Ok(new
            {
                result.Items,
                result.TotalCount,
                result.Skip,
                result.Take
            });
        })
        .WithName("ListAnimals")
        .RequireAuthorization();
        return routes;
    }
}
