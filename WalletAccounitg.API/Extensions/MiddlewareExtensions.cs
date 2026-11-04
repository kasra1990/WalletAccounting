using Framework.Presentation.Extensions;
using Scalar.AspNetCore;
using Serilog;

namespace WalletAccounting.API.Extensions;

public static class MiddlewareExtensions
{
    extension(WebApplication app)
    {
        public void UseMiddleware()
        {
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
                app.MapGet("/", () => Results.Redirect("/scalar")).WithTags("Root");
            }

            app.MapEndpoints();
            app.UseHttpsRedirection();
        }
    }
}