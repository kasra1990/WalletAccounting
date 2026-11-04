using Microsoft.AspNetCore.Routing;

namespace Framework.Presentation;

/// <summary>Defines a discoverable group of HTTP routes that can be mapped independently of host startup code.</summary>
public interface IEndpoint
{
    /// <summary>Registers this endpoint's routes on the application's route builder.</summary>
    /// <param name="builder">The route builder receiving this endpoint's routes.</param>
    void MapEndpoint(IEndpointRouteBuilder builder);
}
