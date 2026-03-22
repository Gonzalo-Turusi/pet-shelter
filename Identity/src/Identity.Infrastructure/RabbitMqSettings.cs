namespace Identity.Infrastructure;

public class RabbitMqSettings
{
    public const string SectionName = "RabbitMQ";
    public string Host { get; set; } = "";
    public int Port { get; set; } = 5672;
    /// <summary>Requerido. Configurar vía RabbitMQ__UserName (env) o User Secrets.</summary>
    public string UserName { get; set; } = "";
    /// <summary>Requerido. Configurar vía RabbitMQ__Password (env) o User Secrets.</summary>
    public string Password { get; set; } = "";
}
