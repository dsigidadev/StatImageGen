using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using StatImageGen.Api.Core.Infrasrtuctures;
using StatImageGen.Api.Presentation.Definition;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
builder.Services.AddServices(config);
builder.Services.AddHealthChecks()
    .AddNpgSql(config.GetConnectionString(nameof(AppDbContext)),
        name: "Npgsql check",
        healthQuery: "SELECT 1 FROM public.Template LIMIT 1;",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] {"sql", "healthcheck"});
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.ConfigureExceptionHandler();
app.MigrateDatabase();
app.LoadTemplates();
app.MapEndpoints();
app.Run();
