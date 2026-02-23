using FluentValidation;
using Microsoft.AspNetCore.Routing;
using PetsRegistry.Api;
using PetsRegistry.Application;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Endpoints;

public static class UpdateCat
{
    public static IEndpointRouteBuilder MapUpdateCat(this IEndpointRouteBuilder routes)
    {
        routes.MapPut("/animals/{id:guid}/cat", async (
            Guid id,
            UpdateCatRequest request,
            AnimalService service,
            IValidator<UpdateCatRequest> validator,
            CancellationToken ct) =>
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid) return validation.ToValidationProblem();
            var animal = await service.UpdateCatAsync(id, request, ct);
            return animal != null ? Results.Ok(animal) : Results.NotFound();
        })
        .WithName("UpdateCat");
        return routes;
    }
}
