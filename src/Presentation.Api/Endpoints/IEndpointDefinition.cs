namespace Presentation.Api.Endpoints;

public interface IEndpointDefinition
{
  void MapEndpoints(IEndpointRouteBuilder app);
}
