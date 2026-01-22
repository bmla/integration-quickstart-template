using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Configurations.Filters;
public static class RequestPathFilter
{
  public static bool IsExcludedPath(string? requestPath, string? statusCode, IConfiguration configuration)
  {
    var hangfireDashboardPath = configuration["Hangfire:DashboardPath"] ?? "";
    requestPath ??= "";
    statusCode ??= "";

    if ((requestPath.Equals("/health", StringComparison.OrdinalIgnoreCase) && statusCode.Equals("200"))
        || (requestPath.Contains("/alive", StringComparison.OrdinalIgnoreCase) && statusCode.Equals("200")))
    {
      return true;
    }

    if (requestPath.Contains(hangfireDashboardPath) && requestPath.Contains("/stats"))
    {
      return true;
    }

    return false;
  }
}
