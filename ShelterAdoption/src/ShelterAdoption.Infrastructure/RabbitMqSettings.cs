namespace ShelterAdoption.Infrastructure;

public class RabbitMqSettings
{
    public const string SectionName = "RabbitMQ";
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";

    public string ConnectionUri => $"amqp://{UserName}:{Password}@{Host}:{Port}";
}
