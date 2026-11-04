using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Framework.Presentation.Extensions;


/// <summary>Discovers endpoint classes from an assembly and maps their routes into a web application.</summary>
public static class EndpointExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers each concrete IEndpoint implementation found in the supplied assembly.</summary>
        /// <param name="services">The service collection receiving endpoint registrations.</param>
        /// <param name="assembly">The assembly to scan for endpoint classes.</param>
        /// <returns>The service collection, allowing registration calls to be chained.</returns>
        public IServiceCollection AddEndpoints(Assembly assembly)
        {
            // Create registrations only for concrete endpoint classes that can be instantiated by DI.
            var serviceDescriptors = assembly
                .GetTypes()
                // t is each discovered type; retain only concrete implementations of IEndpoint.
                .Where(t =>
                    t.IsClass
                    && t.IsAssignableTo(typeof(IEndpoint))
                    && t is { IsAbstract: false, IsInterface: false }
                )
                // endpointType is the concrete class DI will instantiate when an IEndpoint is requested.
                .Select(endpointType => ServiceDescriptor.Transient(typeof(IEndpoint), endpointType));

            services.TryAddEnumerable(serviceDescriptors);

            return services;
        }
    }

    extension(WebApplication app)
    {
        /// <summary>Resolves all registered endpoints and asks each one to add its routes to the application.</summary>
        /// <param name="app">The built web application whose route table will receive the endpoints.</param>
        /// <returns>The same application so startup configuration can be chained.</returns>
        public WebApplication MapEndpoints()
        {
            // Resolve endpoint instances after the application's service provider has been built.
            var endpoints = app.Services.GetServices<IEndpoint>();

            // endpoint is a registered route group responsible for mapping its own HTTP operations.
            foreach (var endpoint in endpoints)
            {
                // Delegate route definitions to the endpoint that owns them.
                endpoint.MapEndpoint(app);
            }

            return app;
        }
    }
}
