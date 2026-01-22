using Application.Customers;
using Mediator;

namespace Presentation.Api.Endpoints;

public class CustomerEndpoints : IEndpointDefinition
{
  public void MapEndpoints(IEndpointRouteBuilder app)
  {
    var group = app.MapGroup("/customers")
        .WithTags("Customers")
        .WithOpenApi();

    group.MapPost("/", CreateCustomer);
    group.MapGet("/{id:guid}", GetCustomer)
      .WithName("GetCustomerById");
  }

  private static async Task<IResult> CreateCustomer(CreateCustomerCommand command, IMediator mediator)
  {
    var id = await mediator.Send(command);
    return Results.CreatedAtRoute("GetCustomerById", new { id }, id);
  }

  private static async Task<IResult> GetCustomer(Guid id, IMediator mediator)
  {
    var result = await mediator.Send(new GetCustomerByIdQuery(id));
    return result is not null ? Results.Ok(result) : Results.NotFound();
  }
}
