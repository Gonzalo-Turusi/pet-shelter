using EventEcho.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection(RabbitMqSettings.SectionName));
builder.Services.AddSingleton<EventStore>();
builder.Services.AddHostedService<EventEchoWorker>();

var app = builder.Build();

app.MapGet("/events", (EventStore store) => Results.Ok(store.GetAll()));

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "EventEcho" }));

app.Run();
