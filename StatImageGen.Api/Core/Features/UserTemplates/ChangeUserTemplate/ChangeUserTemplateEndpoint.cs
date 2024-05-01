using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace StatImageGen.Api.Core.Features;

public class ChangeUserTemplateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("api/user-templates/{userId}/change/{newTemplateId}", async (
            long userId, long newTemplateId, [FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(
                new ChangeUserTemplateRequest(userId, newTemplateId));
            return result.IsError ? Results.BadRequest(result) : Results.Ok(result);
        })
            .WithSummary("Обновить текущий шаблон пользователя")
            .WithTags(Tags.UserTemplates)
            .WithOpenApi();
    }
}