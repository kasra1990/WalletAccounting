using Microsoft.AspNetCore.Routing;

namespace Framework.Presentation;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder builder);
}