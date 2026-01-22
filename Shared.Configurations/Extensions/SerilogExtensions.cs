using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Shared.Configurations.Filters;

namespace Shared.Configurations.Extensions;
public static class SerilogExtensions
{
  public static IServiceCollection AddCustomSerilog(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
  {
    services.AddSerilog((sp, loggerConfiguration) =>
    {
      loggerConfiguration.ConfigureLogging(environment, configuration, sp);
    });

    return services;
  }

  private static void ConfigureLogging(
        this LoggerConfiguration loggerConfiguration,
        IHostEnvironment env,
        IConfiguration configuration,
        IServiceProvider services)
  {
    loggerConfiguration
        .Filter.ByExcluding(logEvent =>
        {
          logEvent.Properties.TryGetValue("RequestPath", out var requestPathValue);
          logEvent.Properties.TryGetValue("StatusCode", out var statusCodeValue);
          var requestPath = requestPathValue?.ToString().Trim('"');
          var statusCode = statusCodeValue?.ToString().Trim('"');

          var isPathExcluded = RequestPathFilter.IsExcludedPath(requestPath, statusCode, configuration);

          return isPathExcluded;
        })
        .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
        .ReadFrom.Configuration(configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("ApplicationName", env.ApplicationName)
        .Enrich.WithProperty("Environment", env.EnvironmentName);

    if (env.IsLocal())
    {
      loggerConfiguration.WriteTo.OpenTelemetry(options =>
      {
        options.Endpoint = configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] ?? "http://localhost:18889";
        options.ResourceAttributes = new Dictionary<string, object>
        {
          ["service.name"] = env.ApplicationName,
          ["service.instance.id"] = Environment.MachineName
        };
      });
    }
    else
    {
      var telemetryConfig = services.GetService<TelemetryConfiguration>();
      if (telemetryConfig != null)
      {
        loggerConfiguration.WriteTo.ApplicationInsights(
            telemetryConfig,
            TelemetryConverter.Traces);
      }
    }
  }
}
