using FluentValidation;
using Microsoft.AspNetCore.Routing;
using PetsRegistry.Api;
using PetsRegistry.Application;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Endpoints;

public static class UpdateMicrochip
{
    public static IEndpointRouteBuilder MapUpdateMicrochip(this IEndpointRouteBuilder routes)
    {
        routes.MapPut("/animals/{id:guid}/microchip", async (
            Guid id,
            MicrochipRequest request,
            AnimalService service,
            IValidator<MicrochipRequest> validator,
            CancellationToken ct) =>
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid) return validation.ToValidationProblem();
            var animal = await service.SetMicrochipAsync(id, request, ct);
            return animal != null ? Results.Ok(animal) : Results.NotFound();
        })
        .WithName("UpdateMicrochip");
        return routes;
    }
}
