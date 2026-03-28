using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace PetsRegistry.Infrastructure.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddKeycloakAuthorization(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy("ShelterStaff", policy =>
                policy.RequireAssertion(context =>
                {
                    if (context.User.Identity?.IsAuthenticated != true)
                        return false;

                    return context.User.HasClaim(c => 
                        c.Type == "realm_access" && 
                        c.Value.Contains("\"shelter-staff\""));
                }));

        return services;
    }
}
