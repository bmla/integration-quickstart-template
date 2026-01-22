using Application.Abstractions.External;
using Application.Abstractions.Persistence;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;
using Shared.Configurations.Options;

namespace Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services)
  {
    services.AddDbContext<AppDbContext>((serviceProvider, options) =>
    {
      var connectionStrings = serviceProvider.GetRequiredService<IOptions<ConnectionStringsOptions>>().Value;
      options.UseSqlServer(connectionStrings.SqlServer);
    });
    services.AddScoped<ICustomerRepository, CustomerRepository>();

    services.AddRefitClient<IJsonPlaceholderApiClient>()
    .ConfigureHttpClient(c =>
    {
      c.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
    });

    return services;
  }
}
