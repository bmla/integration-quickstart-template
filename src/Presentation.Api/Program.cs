using Application;
using Application.Customers;
using FluentValidation;
using FluentValidation.AspNetCore;
using Hangfire;
using Infrastructure;
using Microsoft.Extensions.Options;
using Presentation.Api.Endpoints;
using Serilog;
using Shared.Configurations.Extensions;
using Shared.Configurations.Options;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
  var builder = WebApplication.CreateBuilder(args);

  builder.Services.AddOpenTelemetry(builder.Configuration, builder.Environment);
  builder.Logging.ClearProviders();
  builder.Services.AddCustomSerilog(builder.Configuration, builder.Environment);

  builder.Services.Configure<HangfireOptions>(builder.Configuration.GetSection("Hangfire"));
  builder.Services.Configure<ConnectionStringsOptions>(builder.Configuration.GetSection("ConnectionStrings"));

  builder.Services.AddApplication();
  builder.Services.AddInfrastructure();

  builder.Services.AddHangfire();

  builder.Services.AddEndpointsApiExplorer();
  builder.Services.AddSwaggerGen();

  builder.Services.AddFluentValidationAutoValidation();
  builder.Services.AddValidatorsFromAssemblyContaining<CreateCustomerValidator>();

  builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
  builder.Services.AddProblemDetails();

  builder.Services.AddHealthChecks();
  builder.Services.AddHttpContextAccessor();

  var app = builder.Build();
  var hangfireOptions = app.Services.GetRequiredService<IOptions<HangfireOptions>>().Value;

  if (app.Environment.IsLocal() || app.Environment.IsDevelopment())
  {
    app.UseHttpsRedirection();
    app.UseSwagger();
    app.UseSwaggerUI();
  }

  app.UseSerilogRequestLogging();
  app.UseHealthChecks();
  app.UseExceptionHandler();  
  app.UseHangfireDashboard(hangfireOptions.DashboardPath, new DashboardOptions
  {
    Authorization = [new HangfireDashboardAuthFilter(hangfireOptions.DashboardUsername, hangfireOptions.DashboardPassword)]
  });

  app.MapAllEndpoints();

  app.Run();
}
catch (Exception ex)
{
  Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
  Log.CloseAndFlush();
}
