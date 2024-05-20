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
                [FromServices] IMediator mediator) =>
            {
                var cachedValue = memoryCache.Get<ErrorOr<string>>(request.UserId);
                if (cachedValue.Value is not null)
                    return Results.Ok(cachedValue.Value);
                var result = await mediator.Send(request);
                if (result.IsError) return Results.BadRequest(result.Value);
                memoryCache.Set<ErrorOr<string>>(
                    request.UserId,
                    result,
                    TimeSpan.FromSeconds(30));
                return result.IsError ? Results.BadRequest(result.Value) : Results.Ok(result.Value);
            })
                .WithSummary("Создать картинку со статистикой")
                .WithTags(Tags.StatisticsCard)
                .WithOpenApi();
    }
}