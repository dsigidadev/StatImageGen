namespace StatImageGen.Api.Core.Common.Settings;

public record ImageApiSettings
{
    public string BaseUrl { get; set; }
    public string ApiKey { get; set; }
}