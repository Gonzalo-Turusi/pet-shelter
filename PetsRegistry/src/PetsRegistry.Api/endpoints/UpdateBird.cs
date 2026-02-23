using FluentValidation;
using Microsoft.AspNetCore.Routing;
using PetsRegistry.Api;
using PetsRegistry.Application;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Endpoints;

public static class UpdateBird
{
    public static IEndpointRouteBuilder MapUpdateBird(this IEndpointRouteBuilder routes)
    {
        routes.MapPut("/animals/{id:guid}/bird", async (
            Guid id,
            UpdateBirdRequest request,
            AnimalService service,
            IValidator<UpdateBirdRequest> validator,
            CancellationToken ct) =>
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid) return validation.ToValidationProblem();
            var animal = await service.UpdateBirdAsync(id, request, ct);
            return animal != null ? Results.Ok(animal) : Results.NotFound();
        })
        .WithName("UpdateBird");
        return routes;
    }
}
