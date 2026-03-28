using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;

namespace PetsRegistry.Infrastructure.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddKeycloakAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var keycloakAuthority = configuration.GetValue<string>("Keycloak:Authority")
            ?? throw new InvalidOperationException("Keycloak:Authority is not configured");
        var keycloakIssuer = configuration.GetValue<string>("Keycloak:Issuer")
            ?? throw new InvalidOperationException("Keycloak:Issuer is not configured");
 
        var jwksUri = $"{keycloakAuthority}/protocol/openid-connect/certs";
        var httpClient = new HttpClient();
 
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = keycloakIssuer,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    IssuerSigningKeyResolver = (token, securityToken, kid, parameters) =>
                    {
                        var response = httpClient.GetStringAsync(jwksUri).Result;
                        var keys = new JsonWebKeySet(response);
                        return keys.GetSigningKeys();
                    }
                };
            });
 
        services.AddAuthorization(options =>
        {
            options.AddPolicy("ShelterStaff", policy =>
                policy.RequireAssertion(context =>
                {
                    if (context.User.Identity?.IsAuthenticated != true)
                        return false;
 
                    return context.User.HasClaim(c => 
                        c.Type == "realm_access" && 
                        c.Value.Contains("\"shelter-staff\""));
                }));
        });
 
        return services;
    }
}
