using Microsoft.AspNetCore.Http;
using SharedKernel.Domain.Errors;

namespace Framework.Presentation.Extensions;

/// <summary>Maps domain error categories to HTTP status codes for consistent API responses.</summary>
public static class ErrorTypeExtensions
{
    extension(ErrorType type)
    {
        /// <summary>Returns the HTTP status code that best represents the supplied error category.</summary>
        /// <param name="type">The domain error category to map.</param>
        public int ToHttpStatus() => type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Business => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status500InternalServerError,
        };
    }
}
