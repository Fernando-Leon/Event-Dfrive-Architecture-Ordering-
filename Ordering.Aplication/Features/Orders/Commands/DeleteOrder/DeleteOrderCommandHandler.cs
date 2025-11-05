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

namespace Ordering.Aplication.Features.Orders.Commands.DeleteOrder
{
    public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly IEventBus _eventBus;
        private readonly ILogger<DeleteOrderCommandHandler> _logger;

        public DeleteOrderCommandHandler(IOrderRepository orderRepository,
            IMapper mapper,
            IEventBus eventBus,
            ILogger<DeleteOrderCommandHandler> logger)
        {
            _orderRepository = orderRepository ??
                throw new ArgumentNullException(nameof(orderRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        //El metodo handler es propio del patron cqrs recibe una peticion
        public async Task Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            var orderToDelete = await _orderRepository.GetByIdAsync(request.Id);

            if (orderToDelete is null) //o puede ser == null
            {
                _logger.LogError("No existe la orden de compra en la base de datos");
                throw new NotFoundException(nameof(Order), request.Id);
            }
            
            // Publicar evento ANTES de eliminar (para tener los datos de la orden)
            await _eventBus.PublishOrderEventAsync(orderToDelete, "OrderDeleted");
            
            await _orderRepository.DeleteAsync(orderToDelete);
            _logger.LogInformation($"Orden {orderToDelete.Id} se elimino de forma correcta");
        }
    }
}
