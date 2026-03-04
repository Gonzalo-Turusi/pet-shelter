using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using ShelterAdoption.Application.CompleteAdoption;

namespace ShelterAdoption.Api.Endpoints;

public static class CompleteAdoption
{
    public static IEndpointRouteBuilder MapCompleteAdoption(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/v1/adoptions/complete", async (IMediator mediator, CompleteAdoptionRequest body, ILoggerFactory loggerFactory, CancellationToken ct = default) =>
        {
            var log = loggerFactory.CreateLogger("CompleteAdoption");
            log.LogInformation("CompleteAdoption received AnimalId={AnimalId}, PersonId={PersonId}, AnimalIdEmpty={Empty}",
                body.AnimalId, body.PersonId, body.AnimalId == Guid.Empty);

            if (body.AnimalId == Guid.Empty)
                return Results.Json(new { error = "animalId is required and must be a valid GUID." }, statusCode: StatusCodes.Status400BadRequest);
            if (body.PersonId == Guid.Empty)
                return Results.Json(new { error = "personId is required and must be a valid GUID." }, statusCode: StatusCodes.Status400BadRequest);
            try
            {
                var result = await mediator.Send(new CompleteAdoptionCommand(body.AnimalId, body.PersonId), ct);
                if (result.Error != null)
                    return Results.Json(new { error = result.Error }, statusCode: StatusCodes.Status400BadRequest);
                return Results.Created($"/api/v1/adoptions/{result.Adoption!.Id}", new { id = result.Adoption.Id, status = result.Adoption.Status.ToString() });
            }
            catch (Exception ex)
            {
                log.LogError(ex, "CompleteAdoption failed for AnimalId={AnimalId}", body.AnimalId);
                return Results.Json(new { error = "Complete adoption failed.", detail = ex.Message }, statusCode: StatusCodes.Status500InternalServerError);
            }
        })
            .WithName("CompleteAdoption")
            .WithTags("Adoptions");
        return routes;
    }
}

public record CompleteAdoptionRequest(Guid AnimalId, Guid PersonId);
