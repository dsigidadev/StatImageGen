using MediatR;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;

namespace StatImageGen.Api.Core.Features;

public class AddTemplateForUserEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/user-templates", async (
                AddTemplateForUserRequest request,
                [FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(request);
            return result.IsError ? Results.BadRequest(result) : Results.Ok(result);
        })
            .WithSummary("Добавить новый шаблон пользователю")
            .WithTags(Tags.UserTemplates)
            .WithOpenApi();
    }
}