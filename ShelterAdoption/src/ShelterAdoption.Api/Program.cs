using FluentValidation;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Serilog;
using ShelterAdoption.Api;
using ShelterAdoption.Application;
using ShelterAdoption.Application.CompleteAdoption;
using ShelterAdoption.Infrastructure;

// MongoDB driver 3.x: required so Guid fields serialize (otherwise "GuidRepresentation is Unspecified")
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((ctx, cfg) =>
{
    cfg.ReadFrom.Configuration(ctx.Configuration);
    cfg.Enrich.FromLogContext();
    cfg.WriteTo.Console();
});

// MongoDB
builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection(MongoDbSettings.SectionName));
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<MongoDbSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});
builder.Services.AddSingleton<IAdoptionRepository, MongoAdoptionRepository>();
builder.Services.AddSingleton<IAdoptableAnimalViewRepository, MongoAdoptableAnimalViewRepository>();

// RabbitMQ (consumers + outbox publisher)
builder.Services.Configure<RabbitMqSettings>(builder.Configuration.GetSection(RabbitMqSettings.SectionName));
builder.Services.AddSingleton<PetShelter.Contracts.Messaging.IEventPublisher, ShelterAdoption.Infrastructure.Messaging.RabbitMqEventPublisher>();
builder.Services.AddHostedService<ShelterAdoption.Infrastructure.Messaging.AnimalEventsConsumerWorker>();
builder.Services.AddHostedService<ShelterAdoption.Infrastructure.Messaging.AdoptionCompletedFailedConsumerWorker>();

// Outbox (publisher + archive)
builder.Services.Configure<ShelterAdoption.Infrastructure.Outbox.OutboxSettings>(
    builder.Configuration.GetSection(ShelterAdoption.Infrastructure.Outbox.OutboxSettings.SectionName));
builder.Services.AddSingleton<ShelterAdoption.Infrastructure.Outbox.MongoOutboxStore>();
builder.Services.AddSingleton<ShelterAdoption.Infrastructure.Outbox.IOutboxWriter>(sp => sp.GetRequiredService<ShelterAdoption.Infrastructure.Outbox.MongoOutboxStore>());
builder.Services.AddHostedService<ShelterAdoption.Infrastructure.Outbox.OutboxPublisherWorker>();
builder.Services.AddHostedService<ShelterAdoption.Infrastructure.Outbox.OutboxArchiveWorker>();

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CompleteAdoptionCommand).Assembly));
builder.Services.AddTransient(typeof(MediatR.IPipelineBehavior<,>), typeof(ShelterAdoption.Application.Behaviors.ValidationBehavior<,>));

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CompleteAdoptionValidator>();

// Health (custom MongoDB check to avoid AspNetCore.HealthChecks.MongoDb vs MongoDB.Driver 3.x version conflict)
var rHost = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "localhost";
var rPort = builder.Configuration.GetValue<int>("RabbitMQ:Port", 5672);
var rUser = builder.Configuration.GetValue<string>("RabbitMQ:UserName") ?? "guest";
var rPass = builder.Configuration.GetValue<string>("RabbitMQ:Password") ?? "guest";
var rabbitUri = $"amqp://{rUser}:{Uri.EscapeDataString(rPass)}@{rHost}:{rPort}";
builder.Services.AddHealthChecks()
    .AddCheck<ShelterAdoption.Api.Health.MongoDbHealthCheck>("mongodb", tags: new[] { "ready" })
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

app.UseExceptionHandler(appError =>
{
    appError.Run(async context =>
    {
        var ex = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
        if (ex == null)
            return;
        if (ex is FluentValidation.ValidationException validationEx)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";
            var errors = validationEx.Errors.Select(e => e.ErrorMessage).ToList();
            await context.Response.WriteAsJsonAsync(new { errors });
            return;
        }
        var log = context.RequestServices.GetRequiredService<Microsoft.Extensions.Logging.ILoggerFactory>()
            .CreateLogger("ExceptionHandler");
        log.LogError(ex, "Unhandled exception");
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = "An error occurred.", detail = ex.Message });
    });
});

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();

app.MapEndpoints();

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = reg => reg.Tags.Contains("ready") });

app.Run();
