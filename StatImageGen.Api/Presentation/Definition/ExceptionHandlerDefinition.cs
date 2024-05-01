using System.Net;
using System.Text.Json;
using ErrorOr;
using Microsoft.AspNetCore.Diagnostics;

namespace StatImageGen.Api.Presentation.Definition;

public static class ExceptionHandlerDefinition
{
    public static void ConfigureExceptionHandler(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(appError =>
        {
            appError.Run(async context =>
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                if (contextFeature != null)
                {
                    var response = JsonSerializer.Serialize(Error.Failure(
                        context.Response.StatusCode.ToString(),
                        "Internal Server Error."));
                    await context.Response.WriteAsync(response);
                }
            });
        });
    }
}