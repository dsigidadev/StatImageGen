using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace StatImageGen.Api.Core.Features;

public class GetPagedTemplatesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/templates", async (
            [FromServices]IMediator mediator,
            int pageSize = 5, 
            int pageNumber = 1,
            bool withHidden = true) =>
        {
            var result = await mediator.Send(new GetPagedTemplatesRequest(
                pageSize, pageNumber,withHidden));
            return result.IsError ? Results.BadRequest(result) : Results.Ok(result);
        })
        .WithSummary("Получить все шаблоны с пагинацией")
        .WithTags(Tags.Templates)
        .WithOpenApi();
    }
}