using FluentValidation;
using Mediator;

namespace Application.Common;

public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IMessage
{
  public async ValueTask<TResponse> Handle(
      TRequest request,
      MessageHandlerDelegate<TRequest, TResponse> next,
      CancellationToken cancellationToken)
  {
    if (!validators.Any())
      return await next(request, cancellationToken);

    var context = new ValidationContext<TRequest>(request);
    var failures = new List<FluentValidation.Results.ValidationFailure>();

    foreach (var validator in validators)
    {
      var result = await validator.ValidateAsync(context, cancellationToken);
      if (!result.IsValid)
        failures.AddRange(result.Errors);
    }

    if (failures.Count != 0)
      throw new ValidationException(failures);

    return await next(request, cancellationToken);
  }
}
