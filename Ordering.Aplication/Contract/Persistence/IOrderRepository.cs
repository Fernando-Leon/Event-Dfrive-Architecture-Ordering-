using Ordering.Domain.Common.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ordering.Aplication.Contract.Persistence
{
    public interface IOrderRepository : IAsyncRepository<Order>
    {
        Task<IEnumerable<Order>> GetOrdersByUserName(string userName);
    }
}
