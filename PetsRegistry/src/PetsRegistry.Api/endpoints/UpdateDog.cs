using FluentValidation;
using Microsoft.AspNetCore.Routing;
using PetsRegistry.Api;
using PetsRegistry.Application;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Endpoints;

public static class UpdateDog
{
    public static IEndpointRouteBuilder MapUpdateDog(this IEndpointRouteBuilder routes)
    {
        routes.MapPut("/animals/{id:guid}/dog", async (
            Guid id,
            UpdateDogRequest request,
            AnimalService service,
            IValidator<UpdateDogRequest> validator,
            CancellationToken ct) =>
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid) return validation.ToValidationProblem();
            var animal = await service.UpdateDogAsync(id, request, ct);
            return animal != null ? Results.Ok(animal) : Results.NotFound();
        })
        .WithName("UpdateDog");
        return routes;
    }
}
