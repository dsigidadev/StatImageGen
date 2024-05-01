using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StatImageGen.Api.Core.Domain;

namespace StatImageGen.Api.Core.Infrasrtuctures.Configurations;

public class UserTemplatesConfiguration : IEntityTypeConfiguration<UserTemplates>
{
    public void Configure(EntityTypeBuilder<UserTemplates> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
            .ValueGeneratedOnAdd();
    }
}