namespace Presentation.Api.Endpoints;

public static class EndpointRegistrationExtensions
{
  public static void MapAllEndpoints(this IEndpointRouteBuilder app)
  {
    var endpointDefinitions = typeof(Program).Assembly
        .GetTypes()
        .Where(t => t.IsAssignableTo(typeof(IEndpointDefinition)) &&
                    t is { IsInterface: false, IsAbstract: false })
        .Select(Activator.CreateInstance)
        .Cast<IEndpointDefinition>();

    foreach (var endpoint in endpointDefinitions)
    {
      endpoint.MapEndpoints(app);
    }
  }
}
