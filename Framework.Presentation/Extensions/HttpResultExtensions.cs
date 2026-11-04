using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using SharedKernel.Domain.Results;

namespace Framework.Presentation.Extensions;

/// <summary>Converts application Result values into consistent ASP.NET Core HTTP responses.</summary>
public static class HttpResultExtensions
{
    extension(Result result)
    {
        /// <summary>Returns 200 for success or Problem Details with error code and trace id for failure.</summary>
        /// <param name="result">The untyped application result being converted.</param>
        public IResult ToHttpResult()
        {
            if (result.IsSuccess)
                return Results.Ok();
            
            return Results.Problem(
                title: result.Error.Type.ToString(),
                detail: result.Error.Message,
                statusCode: result.Error.Type.ToHttpStatus(),
                extensions: new Dictionary<string, object?>
                {
                    ["errorCode"] = result.Error.Code,
                    ["traceId"] = Activity.Current?.Id ?? Activity.Current?.TraceId.ToString(),
                }
            );
        }

        /// <summary>Returns a compact HTTP 400 response containing the result's error code and message.</summary>
        /// <param name="result">The failed result whose error should be returned.</param>
        public IResult ToBadRequest()
        {
            return Results.BadRequest(
                new { error = result.Error.Code, message = result.Error.Message }
            );
        }

        /// <summary>Provides the same compact HTTP 400 mapping for generic call sites.</summary>
        /// <param name="result">The failed result whose error should be returned.</param>
        public IResult ToBadRequest<T>()
        {
            return Results.BadRequest(
                new { error = result.Error.Code, message = result.Error.Message }
            );
        }

        /// <summary>Returns a compact HTTP 404 response containing the result's error code and message.</summary>
        /// <param name="result">The failed result whose error should be returned.</param>
        public IResult ToNotFound()
        {
            return Results.NotFound(new { error = result.Error.Code, message = result.Error.Message });
        }
    }

    extension<T>(Result<T> result)
    {
        /// <summary>Returns the successful value as HTTP 200 or maps a failure to Problem Details.</summary>
        /// <param name="result">The typed application result being converted.</param>
        public IResult ToHttpResult()
        {
            if (result.IsSuccess)
                return Results.Ok(result.Value);
            return Results.Problem(
                title: result.Error.Type.ToString(),
                detail: result.Error.Message,
                statusCode: result.Error.Type.ToHttpStatus(),
                extensions: new Dictionary<string, object?>
                {
                    // ["category"] = result.Error.Type.Name,
                    ["errorCode"] = result.Error.Code,
                    ["traceId"] = Activity.Current?.Id ?? Activity.Current?.TraceId.ToString(),
                }
            );
        }
    }
    
}
