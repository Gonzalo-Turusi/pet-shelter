using Identity.Application.GetPerson;
using Identity.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Endpoints;

public static class GetPerson
{
    public static void MapGetPerson(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/persons/{id:guid}", async (Guid id, [FromServices] IMediator mediator, CancellationToken ct) =>
        {
            var query = new GetPersonQuery(PersonId.From(id));
            var result = await mediator.Send(query, ct);
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetPerson")
        
        .Produces<GetPersonResult>()
        .Produces(404);
    }
}
