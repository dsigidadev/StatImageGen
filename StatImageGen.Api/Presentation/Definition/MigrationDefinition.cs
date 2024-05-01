using Microsoft.EntityFrameworkCore;
using StatImageGen.Api.Core.Infrasrtuctures;

namespace StatImageGen.Api.Presentation.Definition;

public static class MigrationDefinition
{
    public static void MigrateDatabase(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Database.Migrate();
    }
}
