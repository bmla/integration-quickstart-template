using Application.Abstractions.Persistence;
using Microsoft.Extensions.Logging;

namespace Application.Jobs;

public interface ICustomerCleanupJob
{
  Task Run(CancellationToken ct);
}

public sealed class CustomerCleanupJob : ICustomerCleanupJob
{
  private readonly ICustomerRepository _repo;
  private readonly ILogger<CustomerCleanupJob> _logger;
  public CustomerCleanupJob(ICustomerRepository repo, ILogger<CustomerCleanupJob> logger)
  { _repo = repo; _logger = logger; }

  public async Task Run(CancellationToken ct)
  {
    var threshold = DateTime.UtcNow.AddDays(-30);
    var removed = await _repo.PurgeInactiveSinceAsync(threshold, ct);
    _logger.LogInformation("CustomerCleanupJob removed {Count} inactive customers older than {Threshold}", removed, threshold);
  }
}
