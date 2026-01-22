using Application;
using Hangfire;
using Infrastructure;
using Serilog;
using Shared.Configurations.Extensions;
using Shared.Configurations.Options;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
  var builder = Host.CreateApplicationBuilder(args);

  builder.Services.AddOpenTelemetry(builder.Configuration, builder.Environment);
  builder.Logging.ClearProviders();
  builder.Services.AddCustomSerilog(builder.Configuration, builder.Environment);

  builder.Services.Configure<ConnectionStringsOptions>(builder.Configuration.GetSection("ConnectionStrings"));

  builder.Services.AddApplication();
  builder.Services.AddInfrastructure();

  builder.Services.AddHangfire();
  builder.Services.AddHangfireServer();

  var host = builder.Build();

  host.RegisterHangfireJobs();

  host.Run();
}
catch (Exception ex)
{
  Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
  Log.CloseAndFlush();
}
