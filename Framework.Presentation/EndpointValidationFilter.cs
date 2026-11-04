using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Framework.Presentation;

/// <summary>Validates an endpoint argument with FluentValidation before allowing the endpoint to run.</summary>
/// <typeparam name="TRequest">The request model type this filter validates.</typeparam>
/// <param name="validator">The validator registered for the request model.</param>
public class EndpointValidationFilter<TRequest>(IValidator<TRequest> validator) : IEndpointFilter
{
    /// <summary>Finds the request argument, validates it, and either returns validation errors or invokes the endpoint.</summary>
    /// <param name="context">The current HTTP endpoint invocation and its bound arguments.</param>
    /// <param name="next">The next endpoint-filter or endpoint delegate to invoke after successful validation.</param>
    /// <returns>The validation response or the result returned by the remaining endpoint pipeline.</returns>
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        // Locate the bound request object among route, query, and body arguments.
        var request = context.Arguments.OfType<TRequest>().FirstOrDefault();

        if (request is null)
        {
            return Results.BadRequest("Request body is required.");
        }

        // Honor client disconnects by passing ASP.NET's request-aborted token to validation.
        var validationResult = await validator.ValidateAsync(
            request,
            context.HttpContext.RequestAborted
        );

        if (validationResult.IsValid)
        {
            return await next.Invoke(context);
        }

        return Results.ValidationProblem(validationResult.ToDictionary());
    }
}
