using Microsoft.AspNetCore.Http;
using SharedKernel.Domain.Errors;

namespace Framework.Presentation.Extensions;

public static class ErrorTypeExtensions
{
    extension(ErrorType type)
    {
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