using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Aplication.Contract.Infraestructure;
using Ordering.Aplication.Contract.Persistence;
using Ordering.Aplication.Models;
using Ordering.Domain.Common.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Ordering.Aplication.Features.Orders.Commands.CheckoutOrder
{
    public class CheckoutOrderCommandHandler : IRequestHandler<CheckoutOrderCommand, int>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        private readonly IEventBus _eventBus;
        private readonly ILogger<CheckoutOrderCommandHandler> _logger;

        public CheckoutOrderCommandHandler(
            IOrderRepository orderRepository, 
            IMapper mapper, 
            IEmailService emailService,
            IEventBus eventBus,
            ILogger<CheckoutOrderCommandHandler> logger)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _emailService = emailService;
            _eventBus = eventBus;
            _logger = logger;
        }

        public async Task<int> Handle(CheckoutOrderCommand request, CancellationToken cancellationToken)
        {
            var orderEntity = _mapper.Map<Order>(request);
            var nuevaOrden = await _orderRepository.AddAsync(orderEntity);
            _logger.LogInformation($"Order {nuevaOrden.Id} se creo con exito");
            
            // Publicar evento a RabbitMQ (Infrastructure se encarga de los detalles)
            await _eventBus.PublishOrderEventAsync(nuevaOrden, "OrderCreated");
            
            await SendEmail(nuevaOrden);
            return nuevaOrden.Id;
        }

        private async Task SendEmail(Order order) //Conectar con twilio o sendGrid
        {
            var email = new Email()
            {
                To = order.EmailAddress,
                Body = $@"
                    <h2>¡Orden Creada Exitosamente!</h2>
                    <p>Hola {order.FirstName} {order.LastName},</p>
                    <p>Tu orden #{order.Id} ha sido creada correctamente.</p>
                    <h3>Detalles de la Orden:</h3>
                    <ul>
                        <li><strong>ID de Orden:</strong> {order.Id}</li>
                        <li><strong>Usuario:</strong> {order.UserName}</li>
                        <li><strong>Total:</strong> ${order.TotalPrice:F2}</li>
                        <li><strong>Dirección de Envío:</strong> {order.AddressLine}, {order.State}, {order.Country}</li>
                        <li><strong>Método de Pago:</strong> {order.PaymentMethod}</li>
                    </ul>
                    <p>Gracias por tu compra!</p>
                    <p><em>Ordering System - Event Driven Architecture</em></p>
                ",
                Subject = $"Orden #{order.Id} - Confirmación de Compra"
            };
            try
            {
                await _emailService.SendEmail(email);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Orden {order.Id}" + $" falló un error ocurrió al enviarse el email: " +
                    $"{ex.Message}");
            }
        }
    }
}
