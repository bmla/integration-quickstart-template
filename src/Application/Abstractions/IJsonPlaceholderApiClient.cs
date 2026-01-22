using Refit;

namespace Application.Abstractions.External;

public interface IJsonPlaceholderApiClient
{
  [Get("/posts")]
  Task<IEnumerable<PostResponse>> GetPostsAsync(CancellationToken ct);

  [Get("/posts/{id}")]
  Task<PostResponse> GetPostByIdAsync(int id, CancellationToken ct);

  [Get("/users")]
  Task<IEnumerable<UserResponse>> GetUsersAsync(CancellationToken ct);

  [Get("/users/{id}")]
  Task<UserResponse> GetUserByIdAsync(int id, CancellationToken ct);
}

public record PostResponse(int UserId, int Id, string Title, string Body);
public record UserResponse(int Id, string Name, string Username, string Email, UserAddress Address, string Phone, string Website, UserCompany Company);
public record UserAddress(string Street, string Suite, string City, string Zipcode, AddressGeo Geo);
public record UserCompany(string Name, string CatchPhrase, string Bs);
public record AddressGeo(string Lat, string Lng);
