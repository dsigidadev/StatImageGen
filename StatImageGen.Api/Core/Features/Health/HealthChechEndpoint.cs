using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace StatImageGen.Api.Core.Features.Health;

public class HealthChechEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/health", async (
            [FromServices]HealthCheckService healthCheckService) =>
        {
            var report = await healthCheckService.CheckHealthAsync();
            
            return report.Status == HealthStatus.Healthy ? Results.Ok(report) : Results.BadRequest(report);
        })
            .WithSummary("Проверить все службы приложения")
            .WithTags(Tags.HealthCheck)
            .WithOpenApi();
    }
}