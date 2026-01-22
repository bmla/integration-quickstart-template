using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Shared.Configurations.Extensions;
public static class HealthChecksExtensions
{
  public const string RecursiveSuffix = "recursively";

  public static IApplicationBuilder UseHealthChecks(this IApplicationBuilder app)
  {
    app.UseHealthChecks(
        "/alive",
        new HealthCheckOptions { Predicate = _ => false }
    )
    .UseHealthChecks(
        $"/health-{RecursiveSuffix}",
        new HealthCheckOptions
        {
          ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
          Predicate = healthCheck => healthCheck.Tags.Any(
                  x => x.Equals(
                      RecursiveSuffix,
                      StringComparison.OrdinalIgnoreCase
                  )
              ),
          ResultStatusCodes =
            {
                    [HealthStatus.Healthy] = StatusCodes.Status200OK,
                    [HealthStatus.Degraded] = StatusCodes.Status200OK,
                    [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
            }
        }
    )
    .UseHealthChecks(
        "/health",
        new HealthCheckOptions
        {
          ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
          Predicate = healthCheck => !healthCheck.Tags.Any(
                  x => x.Equals(
                      RecursiveSuffix,
                      StringComparison.OrdinalIgnoreCase
                  )
              ),
          ResultStatusCodes =
            {
                    [HealthStatus.Healthy] = StatusCodes.Status200OK,
                    [HealthStatus.Degraded] = StatusCodes.Status200OK,
                    [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
            }
        }
    );


    return app;
  }
}
