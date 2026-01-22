using Azure.Monitor.OpenTelemetry.Exporter;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Shared.Configurations.Filters;

namespace Shared.Configurations.Extensions;

public static class OpenTelemetryExtension
{
  public static IServiceCollection AddOpenTelemetry(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
  {
    var hangfireDashboardPath = configuration["Hangfire:DashboardPath"];
    var otelExporterOtlpEndpoint = configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];
    var applicationInsightsConnectionString = configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];

    services.AddOpenTelemetry()
        .ConfigureResource(resource => resource
            .AddService(environment.ApplicationName)
            .AddTelemetrySdk()
            .AddEnvironmentVariableDetector()
            .AddAttributes([
              new KeyValuePair<string, object>("service.instance.id", Environment.MachineName)
            ]))
        .WithTracing(tracing => tracing
            .AddAspNetCoreInstrumentation(options =>
            {
              options.RecordException = true;
              options.EnrichWithException = (activity, exception) =>
              {
                if (exception.Source != null)
                {
                  activity.SetTag("exception.source", exception.Source);
                }
              };
              options.Filter = httpContext =>
              {
                var requestPath = httpContext.Request.Path.ToString();
                var statusCode = httpContext.Response.StatusCode.ToString();

                var isPathExcluded = RequestPathFilter.IsExcludedPath(statusCode, requestPath, configuration);

                return !isPathExcluded;
              };
            })
            .AddHttpClientInstrumentation()
            .AddSqlClientInstrumentation(o => o.SetDbStatementForText = true)
            .AddNpgsql()
            .AddProcessor<HangfireSqlFilterProcessor>()
            .AddSource("Mediator"))
        .WithMetrics(metrics => metrics
            .AddAspNetCoreInstrumentation()
            .AddRuntimeInstrumentation()
            .AddHttpClientInstrumentation());

    if (environment.IsLocal())
    {
        services.AddOpenTelemetry().UseOtlpExporter();
    }
    else if (!string.IsNullOrWhiteSpace(applicationInsightsConnectionString))
    {
      services.AddOpenTelemetry().UseAzureMonitorExporter(config =>
      {
        config.ConnectionString = applicationInsightsConnectionString;
      });
    }

    return services;
  }
}
