namespace StatImageGen.Api.Core.Features.Responses;

public class ChangeTemplateResponse
{
    public ChangeTemplateResponse(string oldTemplate, string newTemplate)
    {
        OldTemplate = oldTemplate;
        NewTemplate = newTemplate;
    }

    public string OldTemplate { get; init; }
    public string NewTemplate { get; init; }
}