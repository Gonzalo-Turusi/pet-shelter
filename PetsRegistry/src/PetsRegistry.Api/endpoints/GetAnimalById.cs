using Microsoft.AspNetCore.Routing;
using PetsRegistry.Application;

namespace PetsRegistry.Api.Endpoints;

public static class GetAnimalById
{
    public static IEndpointRouteBuilder MapGetAnimalById(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/animals/{id:guid}", async (
            Guid id,
            AnimalService service,
            CancellationToken ct) =>
        {
            var animal = await service.GetByIdAsync(id, ct);
            return animal != null ? Results.Ok(animal) : Results.NotFound();
        })
        .WithName("GetAnimal");
        return routes;
    }
}
