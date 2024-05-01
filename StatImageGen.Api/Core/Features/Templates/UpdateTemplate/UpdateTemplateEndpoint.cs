using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace StatImageGen.Api.Core.Features;

public class UpdateTemplateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("api/templates", async (
                UpdateTemplateRequest request, [FromServices]IMediator mediator) =>
            {
                var result = await mediator.Send(request);
                return result.IsError ? Results.BadRequest(result) : Results.Ok(result);
            })
            .WithSummary("Обновить шаблон")
            .WithTags(Tags.Templates)
            .WithOpenApi();
    }
}