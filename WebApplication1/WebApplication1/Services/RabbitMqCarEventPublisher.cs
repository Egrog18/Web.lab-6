using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using WebApi.Models;

namespace WebApi.Services;

public class RabbitMqCarEventPublisher : ICarEventPublisher
{
    private readonly ConnectionFactory _factory;
    private readonly string _exchangeName;
    private readonly string _queueName;

    public RabbitMqCarEventPublisher(IConfiguration configuration)
    {
        var rabbitSection = configuration.GetSection("RabbitMQ");
        _exchangeName = rabbitSection.GetValue<string>("ExchangeName") ?? "cars_events_exchange";
        _queueName = rabbitSection.GetValue<string>("QueueName") ?? "cars_events_queue";

        _factory = new ConnectionFactory
        {
            HostName = rabbitSection.GetValue<string>("Host") ?? "localhost",
            Port = rabbitSection.GetValue<int?>("Port") ?? AmqpTcpEndpoint.UseDefaultPort,
            UserName = rabbitSection.GetValue<string>("User") ?? ConnectionFactory.DefaultUser,
            Password = rabbitSection.GetValue<string>("Password") ?? ConnectionFactory.DefaultPass
        };
    }

    public void PublishEvent(CarEventType eventType, Car car)
    {
        using var connection = _factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.ExchangeDeclare(_exchangeName, ExchangeType.Fanout, durable: true, autoDelete: false);
        channel.QueueDeclare(_queueName, durable: true, exclusive: false, autoDelete: false);
        channel.QueueBind(_queueName, _exchangeName, routingKey: string.Empty);

        var message = JsonSerializer.Serialize(new
        {
            eventType = eventType.ToString().ToUpperInvariant(),
            car = new
            {
                car.Id,
                car.Firm,
                car.Model,
                car.Year,
                car.Power,
                car.Color,
                car.Price
            }
        });

        var body = Encoding.UTF8.GetBytes(message);
        var props = channel.CreateBasicProperties();
        props.ContentType = "application/json";

        channel.BasicPublish(_exchangeName, routingKey: string.Empty, basicProperties: props, body: body);
    }
}
