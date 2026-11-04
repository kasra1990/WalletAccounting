using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Abstractions.Mediator;

namespace Framework.Infrastructure.Mediator;

/// <summary>Provides dependency-injection registration for the custom mediator and its request handlers.</summary>
public static class MediatorExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the dispatcher and discovers request handlers in the supplied assembly.</summary>
        /// <param name="assembly">The application assembly to scan for concrete request handlers.</param>
        /// <param name="addOutBoxPipeline">Reserved for optional outbox setup; it currently does not alter registration.</param>
        /// <returns>The same service collection so additional registrations can be chained.</returns>
        public IServiceCollection AddMediator(Assembly assembly,
            bool addOutBoxPipeline = false)
        {
            services.AddScoped<IDispatcher, Dispatcher>();
            RegisterRequestHandlers(services, assembly);
            return services;    
        }
    }
    
    /// <summary>Scans an assembly and registers each concrete request-handler interface as a scoped service.</summary>
    /// <param name="services">The dependency-injection collection receiving handler registrations.</param>
    /// <param name="assembly">The assembly whose types should be inspected.</param>
    private static void RegisterRequestHandlers(IServiceCollection services, Assembly assembly)
    {
        // This open generic definition identifies every request-handler contract implemented by a type.
        var handlerInterfaceType = typeof(IRequestHandler<,>);

        // Limit discovery to concrete, non-generic classes that can be constructed by dependency injection.
        var types = assembly
            .GetTypes()
            // t is one type from the scanned assembly; keep only concrete classes implementing a handler contract.
            .Where(t =>
                t is { IsClass: true, IsAbstract: false, IsGenericType: false }
                // i is one implemented interface; match the open generic handler definition.
                && t.GetInterfaces()
                    .Any(i =>
                        i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterfaceType
                    )
            );

        // handlerType is one discovered concrete class that implements at least one request-handler contract.
        foreach (var handlerType in types)
        {
            // A class may handle more than one request, so register each closed handler interface it implements.
            var interfaces = handlerType
                .GetInterfaces()
                .Where(i =>
                    i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterfaceType
                );

            // Register every closed handler contract so each request type resolves to its handler.
            foreach (var handlerInterface in interfaces)
            {
                // Scoped lifetime shares the handler's dependencies for the duration of one request scope.
                services.AddScoped(handlerInterface, handlerType);
            }
        }
    }
}
