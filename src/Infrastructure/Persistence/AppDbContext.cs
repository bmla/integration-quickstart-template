using Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext : DbContext
{
  public DbSet<Customer> Customers => Set<Customer>();

  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
