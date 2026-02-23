using FluentValidation;
using MongoDB.Driver;
using PetsRegistry.Api;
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

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateDogRequestValidator>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapEndpoints();

app.Run();
