using MediatR;
using System.Collections.Generic;

namespace Ordering.Aplication.Features.Orders.Queries.GetOrderList
{
    public class GetOrderListQuery : IRequest<List<OrderVM>>
    {
        public string UserName { get; set; } = string.Empty;

        public GetOrderListQuery(string userName)
        {
            UserName = userName ?? throw new System.ArgumentNullException(nameof(userName));
        }
    }
}
