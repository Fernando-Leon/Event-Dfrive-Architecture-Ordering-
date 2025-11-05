using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Aplication.Contract.Infraestructure;
using Ordering.Aplication.Contract.Persistence;
using Ordering.Aplication.Exceptions;
using Ordering.Domain.Common.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Ordering.Aplication.Features.Orders.Commands.UpdateOrder
{
    public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly IEventBus _eventBus;
        private readonly ILogger<UpdateOrderCommandHandler> _logger;

        public UpdateOrderCommandHandler(IOrderRepository orderRepository,
            IMapper mapper, 
            IEventBus eventBus,
            ILogger<UpdateOrderCommandHandler> logger)
        {
            _orderRepository = orderRepository ??
                throw new ArgumentNullException(nameof(orderRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        public async Task Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {
            //entidades por actualizar
            var orderToUpdate = await _orderRepository.GetByIdAsync(request.Id);

            if (orderToUpdate == null)
            {
                _logger.LogError("La orden no existe en la base de datos.");
                throw new NotFoundException(nameof(Order), request.Id);
            }
            _mapper.Map(request, orderToUpdate, typeof(UpdateOrderCommand), typeof(Order));
            await _orderRepository.UpdateAsync(orderToUpdate);
            _logger.LogInformation($"Orden {orderToUpdate.Id} se actualizó de forma correcta");
            
            // Publicar evento de actualización a RabbitMQ
            await _eventBus.PublishOrderEventAsync(orderToUpdate, "OrderUpdated");
        }
    }
}
