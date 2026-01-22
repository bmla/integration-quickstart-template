namespace Application.Abstractions.Persistence;

using Domain.Customers;

public interface ICustomerRepository
{
  Task AddAsync(Customer customer, CancellationToken ct = default);
  Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
  Task<int> CountAsync(CancellationToken ct = default);
  Task<int> PurgeInactiveSinceAsync(DateTime thresholdUtc, CancellationToken ct = default);
}
