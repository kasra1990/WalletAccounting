using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Abstractions.Mediator;

namespace Framework.Infrastructure.Mediator;

public static class MediatorExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddMediator(Assembly assembly,
            bool addOutBoxPipeline = false)
        {
            services.AddScoped<IDispatcher, Dispatcher>();
            RegisterRequestHandlers(services, assembly);
            return services;    
        }
    }
    
    private static void RegisterRequestHandlers(IServiceCollection services, Assembly assembly)
    {
        var handlerInterfaceType = typeof(IRequestHandler<,>);

        var types = assembly
            .GetTypes()
            .Where(t =>
                t is { IsClass: true, IsAbstract: false, IsGenericType: false }
                && t.GetInterfaces()
                    .Any(i =>
                        i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterfaceType
                    )
            );

        foreach (var handlerType in types)
        {
            var interfaces = handlerType
                .GetInterfaces()
                .Where(i =>
                    i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterfaceType
                );

            foreach (var handlerInterface in interfaces)
            {
                services.AddScoped(handlerInterface, handlerType);
            }
        }
    }
}