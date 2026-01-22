using Application.Abstractions.Persistence;
using Mediator;

namespace Application.Customers;

public record GetCustomerByIdQuery(Guid Id) : IQuery<CustomerResponse?>;

public record CustomerResponse(Guid Id, string Name, string Email);

public partial class GetCustomerByIdHandler : IQueryHandler<GetCustomerByIdQuery, CustomerResponse?>
{
  private readonly ICustomerRepository _repository;

  public GetCustomerByIdHandler(ICustomerRepository repository)
  {
    _repository = repository;
  }

  public async ValueTask<CustomerResponse?> Handle(GetCustomerByIdQuery query, CancellationToken cancellationToken)
  {
    var customer = await _repository.GetByIdAsync(query.Id, cancellationToken);

    if (customer is null) return null;

    return new CustomerResponse(customer.Id, customer.Name, customer.Email);
  }
}
