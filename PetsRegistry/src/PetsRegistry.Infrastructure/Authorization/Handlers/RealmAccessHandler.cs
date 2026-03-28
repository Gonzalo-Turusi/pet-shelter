using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using PetsRegistry.Infrastructure.Authorization.Requirements;

namespace PetsRegistry.Infrastructure.Authorization.Handlers;

public class RealmAccessHandler : AuthorizationHandler<RealmAccessRequirement>
{
    private readonly ILogger<RealmAccessHandler> _logger;

    public RealmAccessHandler(ILogger<RealmAccessHandler> logger)
    {
        _logger = logger;
    }

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        RealmAccessRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return Task.CompletedTask;
        }

        var realmAccessClaim = context.User.FindFirst(c => c.Type == "realm_access");
        if (realmAccessClaim != null)
        {
            try
            {
                var realmAccess = System.Text.Json.JsonDocument.Parse(realmAccessClaim.Value);
                var roles = realmAccess.RootElement.GetProperty("roles").EnumerateArray();
                
                if (roles.Any(role => role.GetString() == requirement.RequiredRole))
                {
                    context.Succeed(requirement);
                }
            }
            catch (System.Text.Json.JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to parse realm_access claim for user {UserId}", 
                    context.User.Identity.Name);
            }
        }

        return Task.CompletedTask;
    }
}
