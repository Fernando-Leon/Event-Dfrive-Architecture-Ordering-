using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Ordering.Aplication
{
    /**
     * Metodo de extension por que usa
     *  - Un static
     *  - Usa this
     *  - Realiza las configuraciones necesarias
     *  - Aqui se agrgan los paquetes
     * en: services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
     * Se usa una interfaz si es necesario
     * **/
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            /**
             * Son PipetLines
             * **/
            services.AddAutoMapper(typeof(ApplicationServiceRegistration).Assembly);
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            // services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehavior<,>));
            //El trasient Pasa los datos hasta el destino, realiza un camino hasta llegar a la meta y puede estar ligado a una respuesta
            //Se puede usar para una conexion para bd
            // services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            //El singleton es usable en una sola instancia para uno solo, solo llega hasta un lugar y no da una respuesta
            // services.AddSingleton<IValidatorFactory, ServiceProviderValidationFactory>();
            //El scopped Cuanto dura el objeto, es como mantener algo hasta el punto que querramos (puede ser global su alcance o parcial)
            //Puede tener una conexion o varias a la bd
            // services.AddScoped<IValidatorInterceptor, ValidatorInterceptor>();
            return services;
        }

    }
}
