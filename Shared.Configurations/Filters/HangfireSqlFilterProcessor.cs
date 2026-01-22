using OpenTelemetry;
using System.Diagnostics;

namespace Shared.Configurations.Filters;
public class HangfireSqlFilterProcessor : BaseProcessor<Activity>
{
  public override void OnEnd(Activity activity)
  {
    var dbStatement = activity.GetTagItem("db.statement")?.ToString();

    if (!string.IsNullOrEmpty(dbStatement) &&
        dbStatement.Contains("hangfire", StringComparison.OrdinalIgnoreCase))
    {
      activity.ActivityTraceFlags &= ~ActivityTraceFlags.Recorded;
    }
  }
}
