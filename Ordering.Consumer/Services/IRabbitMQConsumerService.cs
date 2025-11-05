using System.Threading;
using System.Threading.Tasks;

namespace Ordering.Consumer.Services
{
    public interface IRabbitMQConsumerService
    {
        Task StartAsync(CancellationToken cancellationToken);
        Task StopAsync(CancellationToken cancellationToken);
    }
}
