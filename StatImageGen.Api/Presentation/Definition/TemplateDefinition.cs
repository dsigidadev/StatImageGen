using StatImageGen.Api.Core;

namespace StatImageGen.Api.Presentation.Definition;

public static class TemplateDefinition
{
    public static WebApplication LoadTemplates(this WebApplication host)
    {
        using (var scope = host.Services.CreateScope())
        {
            var templateLoader = scope.ServiceProvider.GetRequiredService<ITemplateLoader>();
            try
            {
                templateLoader.Load();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
        
        return host;
    }
}