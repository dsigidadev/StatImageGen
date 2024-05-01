using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace StatImageGen.Api.Core.Features;

public class DeleteTemplateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("api/templates", async (
                long templateId,
                [FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new DeleteTemplateRequest(templateId));
            return result.IsError ? Results.BadRequest(result) : Results.Ok(result);
        })
        .WithSummary("Удалить шаблон")
        .WithTags(Tags.Templates)
        .WithOpenApi();
    }
}