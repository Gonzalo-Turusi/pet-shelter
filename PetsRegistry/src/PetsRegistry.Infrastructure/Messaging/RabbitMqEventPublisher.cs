using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using PetShelter.Contracts.Messaging;
using RabbitMQ.Client;

namespace PetsRegistry.Infrastructure.Messaging;

public class RabbitMqEventPublisher : IEventPublisher, IDisposable
{
    private readonly RabbitMqSettings _settings;
    private IConnection? _connection;
    private IModel? _channel;
    private readonly object _lock = new();

    public RabbitMqEventPublisher(IOptions<RabbitMqSettings> options)
    {
        _settings = options.Value;
    }

    private IModel GetChannel()
    {
        if (_channel != null && _channel.IsOpen) return _channel;
        lock (_lock)
        {
            if (_channel != null && _channel.IsOpen) return _channel;
            var factory = new ConnectionFactory
            {
                HostName = _settings.Host,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password
            };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _channel.ExchangeDeclare(_settings.AnimalEventsExchange, ExchangeType.Topic, durable: true);
            _channel.ExchangeDeclare(AdoptionEventsConstants.ExchangeName, ExchangeType.Topic, durable: true);
            return _channel;
        }
    }

    public Task PublishAsync<T>(string topic, string routingKey, T payload, CancellationToken ct = default) where T : class
    {
        var json = JsonSerializer.Serialize(payload);
        return PublishRawAsync(topic, routingKey, json, ct);
    }

    public Task PublishRawAsync(string exchange, string routingKey, string jsonPayload, CancellationToken ct = default)
    {
        var channel = GetChannel();
        var body = Encoding.UTF8.GetBytes(jsonPayload);
        var props = channel.CreateBasicProperties();
        props.ContentType = "application/json";
        props.Persistent = true;
        channel.BasicPublish(exchange, routingKey, props, body);
        return Task.CompletedTask;
    }

    public void Dispose() => _channel?.Close();
}
