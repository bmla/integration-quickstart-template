using Application.Abstractions.Persistence;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
  private readonly Persistence.AppDbContext _db;
  public CustomerRepository(Persistence.AppDbContext db) => _db = db;

  public async Task AddAsync(Customer customer, CancellationToken ct = default)
  {
    _db.Customers.Add(customer);
    await _db.SaveChangesAsync(ct);
  }

  public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
  {
    return await _db.Customers
        .AsNoTracking()
        .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
  }

  public Task<int> CountAsync(CancellationToken ct = default)
      => _db.Customers.CountAsync(cancellationToken: ct);

  public async Task<int> PurgeInactiveSinceAsync(DateTime thresholdUtc, CancellationToken ct = default)
  {
    var toRemove = await _db.Customers.Where(c => c.LastActiveUtc != null && c.LastActiveUtc < thresholdUtc).ToListAsync(ct);
    _db.Customers.RemoveRange(toRemove);
    await _db.SaveChangesAsync(ct);
    return toRemove.Count;
  }
}
