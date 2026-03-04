using EventEcho.Api;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection(RabbitMqSettings.SectionName));
builder.Services.AddSingleton<EventStore>();
builder.Services.AddHostedService<EventEchoWorker>();

var rHost = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "localhost";
var rPort = builder.Configuration.GetValue<int>("RabbitMQ:Port", 5672);
var rUser = builder.Configuration.GetValue<string>("RabbitMQ:UserName") ?? "guest";
var rPass = builder.Configuration.GetValue<string>("RabbitMQ:Password") ?? "guest";
var rabbitUri = $"amqp://{rUser}:{Uri.EscapeDataString(rPass ?? "")}@{rHost}:{rPort}";
builder.Services.AddHealthChecks()
    .AddRabbitMQ(rabbitUri, name: "rabbitmq", tags: new[] { "ready" });

var app = builder.Build();

app.MapGet("/events", (EventStore store) => Results.Ok(store.GetAll()));
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "EventEcho" }));
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = reg => reg.Tags.Contains("ready") });

app.Run();
