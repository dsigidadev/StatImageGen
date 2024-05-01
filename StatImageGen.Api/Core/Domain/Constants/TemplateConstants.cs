namespace StatImageGen.Api.Core.Domain;

public static class TemplateConstants
{
    public static readonly string TemplatesDirectory
        = Path.Combine(Directory.GetCurrentDirectory(), "Templates");
    
    public const string DefaultExtensions = "html";
}