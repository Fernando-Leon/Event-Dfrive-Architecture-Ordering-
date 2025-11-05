using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Ordering.Aplication.Contract.Infraestructure;
using Ordering.Domain.Common.Entities;
using RabbitMQ.Client;

namespace Ordering.Infraestructure.EventMessage
{
    public class RabbitMQEventBus : IEventBus
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<RabbitMQEventBus> _logger;
        private IConnection? _connection;
        private IChannel? _channel;
        private readonly string _exchangeName;

        public RabbitMQEventBus(IConfiguration configuration, ILogger<RabbitMQEventBus> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _exchangeName = configuration["RabbitMQ:ExchangeName"] ?? "orders-exchange";
        }

        private async Task EnsureConnectionAsync()
        {
            if (_connection == null || !_connection.IsOpen)
            {
                var factory = new ConnectionFactory
                {
                    HostName = _configuration["RabbitMQ:Host"] ?? "localhost",
                    Port = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
                    UserName = _configuration["RabbitMQ:Username"] ?? "guest",
                    Password = _configuration["RabbitMQ:Password"] ?? "guest"
                };

                _connection = await factory.CreateConnectionAsync();
                _channel = await _connection.CreateChannelAsync();

                // Declarar el exchange como topic
                await _channel.ExchangeDeclareAsync(
                    exchange: _exchangeName,
                    type: ExchangeType.Topic,
                    durable: true,
                    autoDelete: false
                );

                _logger.LogInformation("Connected to RabbitMQ: {Host}:{Port}", factory.HostName, factory.Port);
            }
        }

        public async Task PublishOrderEventAsync(Order order, string eventType)
        {
            try
            {
                await EnsureConnectionAsync();

                // Mapear de Domain Entity a Event DTO
                var orderEvent = new OrderEvent
                {
                    Id = order.Id,
                    UserName = order.UserName,
                    TotalPrice = order.TotalPrice,
                    FirstName = order.FirstName,
                    LastName = order.LastName,
                    EmailAddress = order.EmailAddress,
                    AddressLine = order.AddressLine,
                    Country = order.Country,
                    State = order.State,
                    ZipCode = order.ZipCode,
                    CardName = order.CardName,
                    CardNumber = order.CardNumber,
                    Expiration = order.Expiration,
                    CVV = order.CVV,
                    PaymentMethod = order.PaymentMethod,
                    EventType = eventType,
                    EventDate = DateTime.UtcNow
                };

                var json = JsonSerializer.Serialize(orderEvent);
                var body = Encoding.UTF8.GetBytes(json);

                string routingKey = eventType.ToLower() switch
                {
                    "ordercreated" => "order.created",
                    "orderupdated" => "order.updated",
                    "orderdeleted" => "order.deleted",
                    _ => "order.unknown"
                };

                await _channel!.BasicPublishAsync(
                    exchange: _exchangeName,
                    routingKey: routingKey,
                    mandatory: false,
                    body: body
                );

                _logger.LogInformation("Event {EventType} published to RabbitMQ for Order {OrderId} with routing key {RoutingKey}", 
                    eventType, order.Id, routingKey);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing event {EventType} for Order {OrderId} to RabbitMQ", eventType, order.Id);
                throw;
            }
        }
    }
}
