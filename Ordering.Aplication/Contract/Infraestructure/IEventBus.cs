using Ordering.Domain.Common.Entities;

namespace Ordering.Aplication.Contract.Infraestructure
{
    public interface IEventBus
    {
        Task PublishOrderEventAsync(Order order, string eventType);
    }
}
