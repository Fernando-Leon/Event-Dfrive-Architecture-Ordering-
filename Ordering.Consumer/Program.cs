using Ordering.Consumer.Services;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<RabbitMQConsumerService>();

var host = builder.Build();
host.Run();
