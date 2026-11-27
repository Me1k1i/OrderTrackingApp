using System.Diagnostics;
using OpenTelemetry;

namespace OrderTracking.Diagnostics;

internal sealed class SafeTraceProcessor : BaseProcessor<Activity>
{
    public override void OnEnd(Activity activity)
    {
        if (activity.Source.Name == "Npgsql")
        {
            activity.DisplayName = "PostgreSQL query";
        }

        if (activity.Status == ActivityStatusCode.Error || activity.GetTagItem("otel.status_code") as string == "ERROR")
        {
            activity.SetStatus(ActivityStatusCode.Error);
        }

        foreach (var tag in activity.TagObjects.ToArray())
        {
            if (tag.Key is not ("http.request.method" or "http.response.status_code" or "http.route"
                or "db.system" or "db.operation" or "messaging.system" or "messaging.destination.name"
                or "messaging.operation.name" or "messaging.operation.type" or "error.type"
                or "order.id" or "order.status" or "order.previous_status" or "order.event.id" or "order.event.type"))
            {
                activity.SetTag(tag.Key, null);
            }
        }
    }
}
