using Microsoft.Extensions.Hosting;

namespace Shared.Configurations.Extensions;

public static class HostEnvironmentExtensions
{
  public static bool IsLocal(this IHostEnvironment hostEnvironment)
  {
    ArgumentNullException.ThrowIfNull(hostEnvironment);

    bool isLocal;

#if DEBUG
    isLocal = true;
#else
        isLocal = hostEnvironment.IsEnvironment("Local");
#endif

    return isLocal;
  }

  public static bool IsTest(this IHostEnvironment hostEnvironment)
  {
    ArgumentNullException.ThrowIfNull(hostEnvironment);

    return hostEnvironment.IsEnvironment("Test");
  }
}
