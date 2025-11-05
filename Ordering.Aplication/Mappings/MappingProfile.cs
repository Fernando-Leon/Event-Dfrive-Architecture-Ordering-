using AutoMapper;
using Ordering.Aplication.Features.Orders.Commands.CheckoutOrder;
using Ordering.Aplication.Features.Orders.Commands.UpdateOrder;
using Ordering.Aplication.Features.Orders.Queries.GetOrderList;
using Ordering.Domain.Common.Entities;

namespace Ordering.Aplication.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Order, OrderVM>().ReverseMap();
            CreateMap<Order, CheckoutOrderCommand>().ReverseMap();
            CreateMap<Order, UpdateOrderCommand>().ReverseMap();

        }
    }
}
