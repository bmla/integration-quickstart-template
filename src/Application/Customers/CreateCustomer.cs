using Application.Abstractions.Persistence;
using Domain.Customers;
using FluentValidation;
using Mediator;

namespace Application.Customers;

public sealed record CreateCustomerCommand(string Email, string Name) : IRequest<Guid>;

public sealed class CreateCustomerValidator : AbstractValidator<CreateCustomerCommand>
{
  public CreateCustomerValidator()
  {
    RuleFor(x => x.Email).NotEmpty().EmailAddress();
    RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
  }
}

public sealed class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
  private readonly ICustomerRepository _repo;
  public CreateCustomerHandler(ICustomerRepository repo)
  {
    _repo = repo;
  }

  public async ValueTask<Guid> Handle(CreateCustomerCommand cmd, CancellationToken ct)
  {
    var customer = new Customer(cmd.Email, cmd.Name);
    await _repo.AddAsync(customer, ct);
    return customer.Id;
  }
}
