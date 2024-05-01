using ErrorOr;

namespace StatImageGen.Api.Presentation;

public class UnauthorizedHttpObjectResult(ErrorOr<string> body) : IResult, IStatusCodeHttpResult
{
    public int? StatusCode => StatusCodes.Status401Unauthorized;

    public async Task ExecuteAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await httpContext.Response.WriteAsJsonAsync(body);
    }

}