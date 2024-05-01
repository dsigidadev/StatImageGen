using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace StatImageGen.Api.Core.Features;

public class GetPagedUserTemplatesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/user-templates/{id}", async (
            long id, [FromServices] IMediator mediator, int pageSize = 5, int pageNumber = 1) =>
        {
            var result = await mediator.Send(new GetPagedUserTemplatesRequest(
                id, pageSize, pageNumber));
            return result.IsError ? Results.BadRequest(result) : Results.Ok(result);
        })
            .WithSummary("Выдает все шаблоны пользователя с пагинацией и текущим")
            .WithTags(Tags.UserTemplates)
            .WithOpenApi();
    }
}