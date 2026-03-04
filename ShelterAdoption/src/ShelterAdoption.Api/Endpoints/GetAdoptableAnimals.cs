using MediatR;
using Microsoft.AspNetCore.Routing;
using ShelterAdoption.Application.GetAdoptableAnimals;

namespace ShelterAdoption.Api.Endpoints;

public static class GetAdoptableAnimals
{
    public static IEndpointRouteBuilder MapGetAdoptableAnimals(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/v1/adoptables", async (IMediator mediator, int skip = 0, int take = 20, CancellationToken ct = default) =>
        {
            var result = await mediator.Send(new GetAdoptableAnimalsQuery(skip, take), ct);
            return Results.Ok(new { items = result.Items, total = result.Total });
        })
            .WithName("GetAdoptableAnimals")
            .WithTags("Adoptables");
        return routes;
    }
}
