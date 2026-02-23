using FluentValidation;
using Microsoft.AspNetCore.Routing;
using PetsRegistry.Api;
using PetsRegistry.Application;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Endpoints;

public static class AddSponsor
{
    public static IEndpointRouteBuilder MapAddSponsor(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/animals/{id:guid}/sponsors", async (
            Guid id,
            AddSponsorRequest request,
            AnimalService service,
            IValidator<AddSponsorRequest> validator,
            CancellationToken ct) =>
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid) return validation.ToValidationProblem();
            try
            {
                var animal = await service.AddSponsorAsync(id, request, ct);
                return animal != null ? Results.Ok(animal) : Results.Problem("Animal not found.", statusCode: 404);
            }
            catch (InvalidOperationException ex)
            {
                return Results.Problem(ex.Message, statusCode: 400);
            }
        })
        .WithName("AddSponsor");
        return routes;
    }
}
