using Hangfire.Dashboard;
using System.Text;

public class HangfireDashboardAuthFilter : IDashboardAuthorizationFilter
{
  private readonly string _user;
  private readonly string _pass;

  public HangfireDashboardAuthFilter(string user, string pass)
  {
    _user = user;
    _pass = pass;
  }

  public bool Authorize(DashboardContext context)
  {
    var httpContext = context.GetHttpContext();
    var header = httpContext.Request.Headers["Authorization"].ToString();

    if (header.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
    {
      var encodedCredentials = header.Substring(6);
      var decodedCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
      var parts = decodedCredentials.Split(':');

      if (parts.Length == 2 && parts[0] == _user && parts[1] == _pass)
      {
        return true;
      }
    }

    // Return the challenge header if not authenticated
    httpContext.Response.Headers.Append("WWW-Authenticate", "Basic realm=\"Hangfire Dashboard\"");
    httpContext.Response.StatusCode = 401;
    return false;
  }
}
