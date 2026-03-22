using Identity.Api;
using Identity.Api.Configuration;
using Identity.Api.Health;
using Identity.Application;
using Identity.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Protocols;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

// MongoDB driver: required so Guid fields serialize (otherwise "GuidRepresentation is Unspecified")
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddInfisicalIfConfigured(builder.Configuration);

// Application + Infrastructure
builder.Services
    .AddIdentityApplication()
    .AddIdentityInfrastructure(builder.Configuration);

// Health (usa IOptions<RabbitMqSettings> ya configurado en Infrastructure; falla al arrancar si faltan credenciales)
builder.Services.AddHealthChecks()
    .AddCheck<MongoDbHealthCheck>("mongodb", tags: new[] { "ready" })
    .AddCheck<RabbitMqHealthCheck>("rabbitmq", tags: new[] { "ready" });

// JWT (required): Keycloak (or any OIDC issuer) must be configured
var jwtAuthority = builder.Configuration["Authentication:JwtBearer:Authority"];
if (string.IsNullOrWhiteSpace(jwtAuthority))
    throw new InvalidOperationException("Missing required configuration: Authentication:JwtBearer:Authority");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = jwtAuthority;
        options.MetadataAddress = $"{jwtAuthority}/.well-known/openid-configuration";
        options.Audience = builder.Configuration["Authentication:JwtBearer:Audience"] ?? "account";
        options.RequireHttpsMetadata = builder.Environment.IsProduction();
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuers = new[] { jwtAuthority },
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Authentication:JwtBearer:Audience"] ?? "account",
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    
    // Allow anonymous access to health checks
    options.AddPolicy("HealthCheckPolicy", policy =>
        policy.RequireAssertion(_ => true));
});

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();
app.MapEndpoints();

// Health checks without authentication
app.MapHealthChecks("/health/live", new HealthCheckOptions { 
    Predicate = _ => false,
    ResponseWriter = HealthCheckResponseWriter.WriteResponse,
    AllowCachingResponses = false
}).AllowAnonymous();

app.MapHealthChecks("/health/ready", new HealthCheckOptions { 
    Predicate = reg => reg.Tags.Contains("ready"),
    ResponseWriter = HealthCheckResponseWriter.WriteResponse,
    AllowCachingResponses = false
}).AllowAnonymous();

app.Run();
