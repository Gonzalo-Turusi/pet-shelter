using FluentValidation;
using Microsoft.AspNetCore.Routing;
using PetsRegistry.Api;
using PetsRegistry.Application;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Endpoints;

public static class EndSponsorship
{
    public static IEndpointRouteBuilder MapEndSponsorship(this IEndpointRouteBuilder routes)
    {
        routes.MapPatch("/animals/{id:guid}/sponsors/{sponsorId:guid}/end", async (
            Guid id,
            Guid sponsorId,
            EndSponsorshipRequest request,
            AnimalService service,
            IValidator<EndSponsorshipRequest> validator,
            CancellationToken ct) =>
        {
            var validation = validator.Validate(request);
            if (!validation.IsValid) return validation.ToValidationProblem();
            try
            {
                var animal = await service.EndSponsorshipAsync(id, sponsorId, request, ct);
                return animal != null ? Results.Ok(animal) : Results.Problem("Animal not found.", statusCode: 404);
            }
            catch (InvalidOperationException ex)
            {
                return Results.Problem(ex.Message, statusCode: 400);
            }
        })
        .WithName("EndSponsorship");
        return routes;
    }
}
