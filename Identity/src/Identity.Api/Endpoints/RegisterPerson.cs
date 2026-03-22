using Identity.Application.RegisterPerson;
using Identity.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Identity.Api.Endpoints;

public static class RegisterPerson
{
    public static void MapRegisterPerson(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/persons", async (
            ClaimsPrincipal user,
            [FromBody] RegisterPersonRequest request,
            [FromServices] IMediator mediator,
            CancellationToken ct) =>
        {
            try
            {
                var sub = user.FindFirst("sub")?.Value;
                if (string.IsNullOrWhiteSpace(sub) || !Guid.TryParse(sub, out var personGuid))
                {
                    return Results.BadRequest(new { error = "Invalid or missing 'sub' claim in access token." });
                }

                var personId = PersonId.From(personGuid);
                var command = new RegisterPersonCommand(personId, request.Email, request.FullName);
                var result = await mediator.Send(command, ct);
                return Results.Created($"/api/persons/{result.PersonId.Value}", new { personId = result.PersonId.Value.ToString() });
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("already registered"))
            {
                return Results.Conflict(new { error = ex.Message });
            }
        })
        .WithName("RegisterPerson")
        
        .Produces(201)
        .Produces(400)
        .Produces(409);
    }
}

public record RegisterPersonRequest(string Email, string? FullName);
