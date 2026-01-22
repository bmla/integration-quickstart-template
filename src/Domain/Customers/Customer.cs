namespace Domain.Customers;

public class Customer
{
  public Guid Id { get; private set; } = Guid.NewGuid();
  public string Email { get; private set; }
  public string Name { get; private set; }
  public DateTime CreatedUtc { get; private set; } = DateTime.UtcNow;
  public DateTime? LastActiveUtc { get; private set; }

  private Customer() { Email = null!; Name = null!; }

  public Customer(string email, string name)
  {
    Email = email; Name = name;
  }

  public void SetActiveNow() => LastActiveUtc = DateTime.UtcNow;
}
