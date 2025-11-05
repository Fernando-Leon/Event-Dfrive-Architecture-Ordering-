using Microsoft.EntityFrameworkCore;
using Ordering.Aplication.Contract.Persistence;
using Ordering.Domain.Common.Entities;
using Ordering.Infraestructure.Persistence;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ordering.Infraestructure.Repositories
{
    public class OrderRepository : RepositoryBase<Order>, IOrderRepository
    {
        public OrderRepository(OrderContext dbContext) : base(dbContext)
        {

        }

        public async Task<IEnumerable<Order>> GetOrdersByUserName(string userName)
        {
            var orderList = await _dbContext.Orders
                .Where(o => o.UserName == userName)
                .ToListAsync();
            return orderList;
        }
        //Pueden usar los metodos de la base
        /*
        public async Task<IEnumerable> GetOrdersAll()
        {
            _dbContext.GetAsync();
        }
        */
    }
}
