using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ordering.Aplication.Contract.Infraestructure;
using Ordering.Aplication.Contract.Persistence;
using Ordering.Aplication.Models;
using Ordering.Infraestructure.EventMessage;
using Ordering.Infraestructure.Mail;
using Ordering.Infraestructure.Persistence;
using Ordering.Infraestructure.Repositories;

namespace Ordering.Infraestructure
{
    public static class InfraestructureServiceRegistration
    {
        public static IServiceCollection AddInfraestructureService(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<OrderContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("OrderingConnectionString")));

            services.AddScoped(typeof(IAsyncRepository<>), typeof(RepositoryBase<>));
            services.AddScoped<IOrderRepository, OrderRepository>();

            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
            services.AddTransient<IEmailService, EmailService>();
            
            // Registrar EventBus para publicar eventos a RabbitMQ
            services.AddSingleton<IEventBus, RabbitMQEventBus>();
            
            return services;
        }
    }
}
