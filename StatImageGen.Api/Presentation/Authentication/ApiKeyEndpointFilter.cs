using ErrorOr;

namespace StatImageGen.Api.Presentation;

public class ApiKeyEndpointFilter(IConfiguration configuration) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue
               (AuthConstants.ApiKeyHeaderName, out var extractedApiKey))
        {
            return new UnauthorizedHttpObjectResult(Error.Failure("API Key missing"));
        }

        var apiKey = configuration.GetValue<string>(AuthConstants.ApiKeySectionName);
        if (!apiKey.Equals(extractedApiKey))
        {
            return new UnauthorizedHttpObjectResult(Error.Failure("Invalid API key"));
        }

        return await next(context);
    }
}