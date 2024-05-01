using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StatImageGen.Api.Core.Domain;
using StatImageGen.Api.Core.Domain.ValueObjects;

namespace StatImageGen.Api.Core.Infrasrtuctures.Configurations;

public class TemplateConfiguration : IEntityTypeConfiguration<Template>
{
    public void Configure(EntityTypeBuilder<Template> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
            .ValueGeneratedOnAdd();

        builder.HasData(new Template[]
        {
            new Template
            {
                Id = 1,
                Name = Templates.Undefined.Value,
                Description = "Выдается всем новичкам сервера.",
                Path = Path.Combine(TemplateConstants.TemplatesDirectory, $"{Templates.Undefined.Value}.html"),
                IsDefault = true
            },
            new Template
            {
                Id = 2,
                Name = Templates.User.Value,
                Description = "Выдается пользователям достигшим 5-го уровня на сервере.",
                Path = Path.Combine(TemplateConstants.TemplatesDirectory, $"{Templates.User.Value}.html"),
                IsDefault = true
            },
            new Template
            {
                Id = 3,
                Name = Templates.Junior.Value,
                Description = "Выдается пользователям достигшим 10-го уровня на сервере.",
                Path = Path.Combine(TemplateConstants.TemplatesDirectory, $"{Templates.Junior.Value}.html"),
                IsDefault = true
            },
            new Template
            {
                Id = 4,
                Name = Templates.Hacker.Value,
                Description = "Выдается пользователям достигшим 15-го уровня на сервере.",
                Path = Path.Combine(TemplateConstants.TemplatesDirectory, $"{Templates.Hacker.Value}.html"),
                IsDefault = true
            }
        });
    }
}