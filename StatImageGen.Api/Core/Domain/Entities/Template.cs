namespace StatImageGen.Api.Core.Domain;

public record Template
{
    public long Id { get; init; }
    public string Name { get; init; }
    public string Description { get; internal set; }
    public string Path { get; init; }
    public bool Hidden { get; private set; }
    public bool IsDefault { get; init; }

    public void Open(bool? value) => Hidden = value ?? Hidden;

    public void ChangeDescription(string? description = null)
    {
        Description = description ?? Description;
    }
    
    public static Template CreateEmpty(string name)
    {
        return new Template()
        {
            Name = name,
            Description = "NONE",
            Hidden = true,
            Path = System.IO.Path
                .Combine(
                    TemplateConstants.TemplatesDirectory, 
                    $"{name}.{TemplateConstants.DefaultExtensions}"),
            IsDefault = false
        };
    }
}