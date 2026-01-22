using Application.Jobs;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Shared.Configurations.Options;

namespace Shared.Configurations.Extensions;
public static class HangfireEnxtensions
{
  public static IServiceCollection AddHangfire(this IServiceCollection services)
  {
    return services.AddHangfire((serviceProvider, config) =>
    {
      var connectionStrings = serviceProvider.GetRequiredService<IOptions<ConnectionStringsOptions>>().Value;
      config.UsePostgreSqlStorage(options =>
      {
        options.UseNpgsqlConnection(connectionStrings.Hangfire);
      });
    });
  }

  public static IHost RegisterHangfireJobs(this IHost host)
  {
    using var scope = host.Services.CreateScope();
    var recurringJobs = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    recurringJobs.AddOrUpdate<ICustomerCleanupJob>(
        "customer-cleanup",
        job => job.Run(CancellationToken.None),
        Cron.Minutely);

    return host;
  }
}
