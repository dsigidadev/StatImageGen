using System.Reflection;
using Microsoft.EntityFrameworkCore;
using StatImageGen.Api.Core.Common.Builders;
using StatImageGen.Api.Core.Common.Settings;
using StatImageGen.Api.Core.Infrasrtuctures;
using StatImageGen.Api.Core.Services;

namespace StatImageGen.Api.Core;

public static class Extensions
{
    public static IServiceCollection AddCore(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(o =>
        {
            o.UseNpgsql(configuration.GetConnectionString(nameof(AppDbContext)));
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddTransient<IHtmlToImageConverter, HtmlToImageConverter>();
        services.AddScoped<IExternalImageStorage, ExternalImageStorage>();
        services.AddScoped<IStatisticsHtmlBuilder, StatisticsHtmlBuilder>();
        
        services.AddScoped<ITemplateCache, TemplateCache>();
        services.AddScoped<ITemplateLoader, TemplateLoader>();
        services.AddScoped<ITemplateService, TemplateService>();
        
        services.Configure<ImageApiSettings>(
            configuration.GetSection(nameof(ImageApiSettings)));
        
        services.AddMediatR(config
            => config.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
        
        return services;
    }
}