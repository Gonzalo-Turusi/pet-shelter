using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using PetShelter.Contracts.Events;
using PetShelter.Contracts.Messaging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace EventEcho.Api;

public class EventStore
{
    private readonly ConcurrentQueue<object> _events = new();
    private const int MaxEvents = 100;

    public void Add(object evt)
    {
        while (_events.Count >= MaxEvents) _events.TryDequeue(out _);
        _events.Enqueue(evt);
    }

    public IReadOnlyList<object> GetAll() => _events.ToArray();
}

public class EventEchoWorker : BackgroundService
{
    private readonly RabbitMqSettings _settings;
    private readonly EventStore _store;

    public EventEchoWorker(IOptions<RabbitMqSettings> options, EventStore store)
    {
        _settings = options.Value;
        _store = store;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _settings.Host,
            Port = _settings.Port,
            UserName = _settings.UserName,
            Password = _settings.Password
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();
        channel.ExchangeDeclare(AnimalEventsConstants.ExchangeName, ExchangeType.Topic, durable: true);
        channel.QueueDeclare(_settings.QueueName, durable: true, exclusive: false, autoDelete: false);
        channel.QueueBind(_settings.QueueName, AnimalEventsConstants.ExchangeName, "animal.status.changed");

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += (_, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                var evt = JsonSerializer.Deserialize<AnimalStatusChangedEvent>(json);
                if (evt != null) _store.Add(evt);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EventEcho: Failed to process message: {ex.Message}");
            }
        };
        channel.BasicConsume(_settings.QueueName, autoAck: true, consumer: consumer);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
