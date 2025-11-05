using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Ordering.Consumer.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Ordering.Consumer.Services
{
    public class RabbitMQConsumerService : BackgroundService
    {
        private readonly ILogger<RabbitMQConsumerService> _logger;
        private readonly IConfiguration _configuration;
        private IConnection _connection = null!;
        private IChannel _channel = null!;
        private string _queueName = string.Empty;
        private int _processingDelayMs;
        private ushort _prefetchCount;

        public RabbitMQConsumerService(
            ILogger<RabbitMQConsumerService> logger,
            IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            
            // Read consumer settings
            _processingDelayMs = _configuration.GetValue<int>("Consumer:ProcessingDelayMs", 0);
            _prefetchCount = _configuration.GetValue<ushort>("Consumer:PrefetchCount", 1);
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("RabbitMQ Consumer Service is starting...");

            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _configuration["RabbitMQ:Host"] ?? "localhost",
                    Port = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
                    UserName = _configuration["RabbitMQ:Username"] ?? "guest",
                    Password = _configuration["RabbitMQ:Password"] ?? "guest",
                    VirtualHost = _configuration["RabbitMQ:VirtualHost"] ?? "/",
                };

                _connection = await factory.CreateConnectionAsync(cancellationToken);
                _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

                _queueName = _configuration["RabbitMQ:QueueName"] ?? "orders-queue";
                var exchangeName = _configuration["RabbitMQ:ExchangeName"] ?? "orders-exchange";
                var routingKey = _configuration["RabbitMQ:RoutingKey"] ?? "order.*";

                // Declare exchange
                await _channel.ExchangeDeclareAsync(
                    exchange: exchangeName,
                    type: ExchangeType.Topic,
                    durable: true,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: cancellationToken);

                // Declare queue
                await _channel.QueueDeclareAsync(
                    queue: _queueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: cancellationToken);

                // Bind queue to exchange
                await _channel.QueueBindAsync(
                    queue: _queueName,
                    exchange: exchangeName,
                    routingKey: routingKey,
                    arguments: null,
                    cancellationToken: cancellationToken);

                // Configure Quality of Service (QoS)
                // prefetchCount controls how many unacknowledged messages a consumer can have
                // Lower value = slower processing but better visibility in queue
                // Higher value = faster processing but messages disappear quickly from queue
                await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: _prefetchCount, global: false, cancellationToken);

                _logger.LogInformation($"Connected to RabbitMQ. Listening on queue: {_queueName}");
                _logger.LogInformation($"Consumer Settings - PrefetchCount: {_prefetchCount}, ProcessingDelay: {_processingDelayMs}ms");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error connecting to RabbitMQ");
                throw;
            }

            await base.StartAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            stoppingToken.ThrowIfCancellationRequested();

            var consumer = new AsyncEventingBasicConsumer(_channel);
            
            consumer.ReceivedAsync += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    
                    _logger.LogInformation($"[{DateTime.Now:HH:mm:ss}] Message received from queue: {_queueName}");
                    _logger.LogInformation($"Routing Key: {ea.RoutingKey}");
                    _logger.LogInformation($"Message: {message}");

                    // Deserialize the order event
                    var orderEvent = JsonConvert.DeserializeObject<OrderEvent>(message);

                    if (orderEvent != null)
                    {
                        await ProcessOrderEventAsync(orderEvent);
                    }

                    // Configurable delay to make messages visible in queue (for testing/demo)
                    if (_processingDelayMs > 0)
                    {
                        _logger.LogInformation($"Delaying processing for {_processingDelayMs}ms...");
                        await Task.Delay(_processingDelayMs);
                    }
                    
                    // Acknowledge the message
                    await _channel.BasicAckAsync(deliveryTag: ea.DeliveryTag, multiple: false);
                    
                    _logger.LogInformation("Message processed successfully");
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError(jsonEx, "Error deserializing message");
                    // Reject and requeue the message
                    await _channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message");
                    // Reject and requeue the message
                    await _channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
                }
            };

            await _channel.BasicConsumeAsync(
                queue: _queueName,
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken);

            _logger.LogInformation("Consumer started. Waiting for messages...");

            // Keep the service running
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }

        private async Task ProcessOrderEventAsync(OrderEvent orderEvent)
        {
            // Here you can process the order event
            // For example: save to database, send notifications, call other services, etc.
            
            _logger.LogInformation("===== Processing Order Event =====");
            _logger.LogInformation($"Event Type: {orderEvent.EventType}");
            _logger.LogInformation($"Order ID: {orderEvent.Id}");
            _logger.LogInformation($"Username: {orderEvent.UserName}");
            _logger.LogInformation($"Total: ${orderEvent.TotalPrice:F2}");
            _logger.LogInformation($"Customer: {orderEvent.FirstName} {orderEvent.LastName}");
            _logger.LogInformation($"Email: {orderEvent.EmailAddress}");
            _logger.LogInformation($"Address: {orderEvent.AddressLine}, {orderEvent.State}, {orderEvent.Country}");
            _logger.LogInformation($"Event Date: {orderEvent.EventDate:yyyy-MM-dd HH:mm:ss}");
            _logger.LogInformation("==================================");

            // Simulate async processing
            await Task.Delay(100);

            // Here you could:
            // - Save to a database
            // - Send email notifications
            // - Update inventory
            // - Call external APIs
            // - Generate reports
            // - etc.
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("RabbitMQ Consumer Service is stopping...");

            if (_channel != null)
            {
                await _channel.CloseAsync(cancellationToken);
                await _channel.DisposeAsync();
            }

            if (_connection != null)
            {
                await _connection.CloseAsync(cancellationToken);
                await _connection.DisposeAsync();
            }

            await base.StopAsync(cancellationToken);
        }
    }
}
