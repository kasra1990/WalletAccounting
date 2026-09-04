using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Framework.Presentation.Extensions;

/*
 * This class provides two extension methods to automatically discover and map endpoints.
 * The idea is that any class that implements IEndpoint becomes active without needing manual registration in Program.cs.
 */
public static class EndpointExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddEndpoints(Assembly assembly)
        {
            var serviceDescriptors = assembly
                .GetTypes()
                .Where(t =>
                    t.IsClass
                    && t.IsAssignableTo(typeof(IEndpoint))
                    && t is { IsAbstract: false, IsInterface: false }
                )
                .Select(endpointType => ServiceDescriptor.Transient(typeof(IEndpoint), endpointType));

            services.TryAddEnumerable(serviceDescriptors);

            return services;
        }
    }

    extension(WebApplication app)
    {
        public WebApplication MapEndpoints()
        {
            var endpoints = app.Services.GetServices<IEndpoint>();

            foreach (var endpoint in endpoints)
            {
                endpoint.MapEndpoint(app);
            }

            return app;
        }
    }
}