using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using SharedKernel.Domain.Results;

namespace Framework.Presentation.Extensions;

public static class HttpResultExtensions
{
    extension(Result result)
    {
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

        public IResult ToBadRequest()
        {
            return Results.BadRequest(
                new { error = result.Error.Code, message = result.Error.Message }
            );
        }

        public IResult ToBadRequest<T>()
        {
            return Results.BadRequest(
                new { error = result.Error.Code, message = result.Error.Message }
            );
        }

        public IResult ToNotFound()
        {
            return Results.NotFound(new { error = result.Error.Code, message = result.Error.Message });
        }
    }

    extension<T>(Result<T> result)
    {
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