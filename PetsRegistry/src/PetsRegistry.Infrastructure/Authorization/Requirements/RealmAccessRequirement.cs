using Microsoft.AspNetCore.Authorization;

namespace PetsRegistry.Infrastructure.Authorization.Requirements;

public class RealmAccessRequirement : IAuthorizationRequirement
{
    public string RequiredRole { get; }

    public RealmAccessRequirement(string requiredRole)
    {
        RequiredRole = requiredRole ?? throw new ArgumentNullException(nameof(requiredRole));
    }
}
