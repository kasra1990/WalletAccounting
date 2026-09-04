using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Framework.Presentation;

public class EndpointValidationFilter<TRequest>(IValidator<TRequest> validator) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        var request = context.Arguments.OfType<TRequest>().FirstOrDefault();

        if (request is null)
        {
            return Results.BadRequest("Request body is required.");
        }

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
