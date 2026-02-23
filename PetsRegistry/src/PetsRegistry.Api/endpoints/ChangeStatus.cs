using FluentValidation;
using Microsoft.AspNetCore.Routing;
using PetsRegistry.Api;
using PetsRegistry.Application;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Endpoints;

public static class ChangeStatus
{
    public static IEndpointRouteBuilder MapChangeStatus(this IEndpointRouteBuilder routes)
    {
        routes.MapPatch("/animals/{id:guid}/status", async (
            Guid id,
            ChangeStatusRequest request,
            AnimalService service,
            IValidator<ChangeStatusRequest> validator,
            CancellationToken ct) =>
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid) return validation.ToValidationProblem();
            var animal = await service.ChangeStatusAsync(id, request, ct);
            return animal != null ? Results.Ok(animal) : Results.NotFound();
        })
        .WithName("ChangeStatus");
        return routes;
    }
}
