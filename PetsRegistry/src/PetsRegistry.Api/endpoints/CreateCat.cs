using FluentValidation;
using Microsoft.AspNetCore.Routing;
using PetsRegistry.Api;
using PetsRegistry.Application;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Endpoints;

public static class CreateCat
{
    public static IEndpointRouteBuilder MapCreateCat(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/animals/cat", async (
            CreateCatRequest request,
            AnimalService service,
            IValidator<CreateCatRequest> validator,
            CancellationToken ct) =>
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid) return validation.ToValidationProblem();
            var animal = await service.CreateCatAsync(request, ct);
            return Results.Created($"/animals/{animal.Id}", animal);
        })
        .WithName("CreateCat");
        return routes;
    }
}
