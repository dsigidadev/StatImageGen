using StatImageGen.Api.Core.Domain.Utils;

namespace StatImageGen.Api.Core.Features.Responses;

public class UserTemplatesResponse
{
    public long UserId { get; set; }
    public PagedList<TemplateResponse> Templates { get; init; }
    public TemplateResponse? Current { get; init; }
}