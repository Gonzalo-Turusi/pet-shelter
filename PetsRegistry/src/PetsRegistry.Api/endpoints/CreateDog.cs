using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using PetsRegistry.Api;
using PetsRegistry.Application;
using PetsRegistry.Application.Dto;
using PetsRegistry.Infrastructure.Authorization.Policies;

namespace PetsRegistry.Api.Endpoints;

public static class CreateDog
{
    public static IEndpointRouteBuilder MapCreateDog(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/animals/dog", async (
            CreateDogRequest request,
            AnimalService service,
            IValidator<CreateDogRequest> validator,
            CancellationToken ct) =>
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid) return validation.ToValidationProblem();
            var animal = await service.CreateDogAsync(request, ct);
            return Results.Created($"/animals/{animal.Id}", animal);
        })
        .RequireAuthorization(AuthorizationPolicies.ShelterStaff)
        .WithName("CreateDog");
        return routes;
    }
}
