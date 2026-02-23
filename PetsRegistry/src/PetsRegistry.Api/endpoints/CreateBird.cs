using FluentValidation;
using Microsoft.AspNetCore.Routing;
using PetsRegistry.Api;
using PetsRegistry.Application;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Endpoints;

public static class CreateBird
{
    public static IEndpointRouteBuilder MapCreateBird(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/animals/bird", async (
            CreateBirdRequest request,
            AnimalService service,
            IValidator<CreateBirdRequest> validator,
            CancellationToken ct) =>
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid) return validation.ToValidationProblem();
            var animal = await service.CreateBirdAsync(request, ct);
            return Results.Created($"/animals/{animal.Id}", animal);
        })
        .WithName("CreateBird");
        return routes;
    }
}
