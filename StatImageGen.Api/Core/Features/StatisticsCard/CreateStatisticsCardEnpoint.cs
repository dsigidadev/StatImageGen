using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace StatImageGen.Api.Core.Features;

public class CreateStatisticsCardEnpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/statistics-card", async (
                [FromBody]CreateStatisticsCardRequest request,
                [FromServices] IMemoryCache memoryCache,
                [FromServices] IMediator mediator,
                [FromServices] ILogger<CreateStatisticsCardEnpoint> logger) =>
            {
                var cachedValue = memoryCache.Get<ErrorOr<string>>(request.UserId);
                if (cachedValue.Value is not null)
                    return Results.Ok(cachedValue.Value);
                var result = await mediator.Send(request);
                if (result.IsError)
                {
                    logger.LogError(string.Join(" ",result.Errors));
                    return Results.BadRequest(result.Value);
                }
                memoryCache.Set<ErrorOr<string>>(
                    request.UserId,
                    result,
                    TimeSpan.FromSeconds(30));
                return Results.Ok(result.Value);
            })
                .WithSummary("Создать картинку со статистикой")
                .WithTags(Tags.StatisticsCard)
                .WithOpenApi();
    }
}