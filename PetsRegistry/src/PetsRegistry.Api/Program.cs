using FluentValidation;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using MongoDB.Driver;
using PetsRegistry.Api;
using PetsRegistry.Api.Health;
using PetsRegistry.Api.Validators;
using PetsRegistry.Application;
using PetsRegistry.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// MongoDB
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection(MongoDbSettings.SectionName));
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<MongoDbSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});
builder.Services.AddScoped<IAnimalRepository, MongoAnimalRepository>();
builder.Services.AddScoped<AnimalService>();

// RabbitMQ
builder.Services.Configure<PetsRegistry.Infrastructure.Messaging.RabbitMqSettings>(
    builder.Configuration.GetSection(PetsRegistry.Infrastructure.Messaging.RabbitMqSettings.SectionName));
builder.Services.AddSingleton<PetShelter.Contracts.Messaging.IEventPublisher, PetsRegistry.Infrastructure.Messaging.RabbitMqEventPublisher>();

// Outbox
builder.Services.Configure<PetsRegistry.Infrastructure.Outbox.OutboxSettings>(
    builder.Configuration.GetSection(PetsRegistry.Infrastructure.Outbox.OutboxSettings.SectionName));
builder.Services.AddSingleton<PetsRegistry.Infrastructure.Outbox.MongoOutboxStore>();
builder.Services.AddSingleton<PetsRegistry.Infrastructure.Outbox.IOutboxWriter>(sp => sp.GetRequiredService<PetsRegistry.Infrastructure.Outbox.MongoOutboxStore>());
builder.Services.AddHostedService<PetsRegistry.Infrastructure.Outbox.OutboxPublisherWorker>();
builder.Services.AddHostedService<PetsRegistry.Infrastructure.Outbox.OutboxArchiveWorker>();
builder.Services.AddSingleton<PetsRegistry.Application.IAdoptionFailureSimulator, AdoptionFailureSimulator>();
builder.Services.AddHostedService<PetsRegistry.Infrastructure.Messaging.AdoptionCompletedConsumerWorker>();

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateDogRequestValidator>();

// Health (custom MongoDB check to avoid AspNetCore.HealthChecks.MongoDb vs MongoDB.Driver 3.x conflict)
var rHost = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "localhost";
var rPort = builder.Configuration.GetValue<int>("RabbitMQ:Port", 5672);
var rUser = builder.Configuration.GetValue<string>("RabbitMQ:UserName") ?? "guest";
var rPass = builder.Configuration.GetValue<string>("RabbitMQ:Password") ?? "guest";
var rabbitUri = $"amqp://{rUser}:{Uri.EscapeDataString(rPass)}@{rHost}:{rPort}";
builder.Services.AddHealthChecks()
    .AddCheck<MongoDbHealthCheck>("mongodb", tags: new[] { "ready" })
    .AddRabbitMQ(rabbitUri, name: "rabbitmq", tags: new[] { "ready" });

// JWT (optional: only when Authentication:JwtBearer:Authority is set, e.g. Keycloak)
var jwtAuthority = builder.Configuration["Authentication:JwtBearer:Authority"];
if (!string.IsNullOrEmpty(jwtAuthority))
{
    builder.Services.AddAuthentication().AddJwtBearer(options =>
    {
        options.Authority = jwtAuthority;
        options.Audience = builder.Configuration["Authentication:JwtBearer:Audience"] ?? "pet-shelter-api";
        options.RequireHttpsMetadata = builder.Environment.IsProduction();
    });
}

builder.Services.AddOpenApi();

var app = builder.Build();

if (!string.IsNullOrEmpty(jwtAuthority))
{
    app.UseAuthentication();
    app.UseAuthorization();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapEndpoints();
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = reg => reg.Tags.Contains("ready") });

app.Run();
