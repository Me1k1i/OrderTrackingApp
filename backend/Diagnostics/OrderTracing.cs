using System.Diagnostics;
using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OrderTracking.Messaging;
using OrderTracking.Models;
using RabbitMQ.Client;

namespace OrderTracking.Diagnostics;

internal static class OrderTracing
{
    private const string ServiceName = "OrderTrackingApp";
    internal static readonly ActivitySource Source = new(ServiceName);

    internal static void AddOrderTracing(this IServiceCollection services, IConfiguration configuration)
    {
        if (!configuration.GetValue<bool>("Tracing:Enabled"))
        {
            return;
        }

        var endpoint = new Uri(configuration.GetRequiredSection("Tracing:Endpoint").Value!);
        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(ServiceName))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation()
                .AddSource(ServiceName, "Npgsql", RabbitMQActivitySource.PublisherSourceName,
                    RabbitMQActivitySource.SubscriberSourceName)
                .AddProcessor(new SafeTraceProcessor())
                .AddOtlpExporter(options =>
                {
                    options.Endpoint = endpoint;
                    options.Protocol = OtlpExportProtocol.Grpc;
                }));
    }

    internal static async Task<T> RunAsync<T>(string name, long? orderId, OrderStatus? status,
        Func<Activity?, Task<T>> operation)
    {
        using var activity = Source.StartActivity(name);
        activity?.SetTag("order.id", orderId);
        activity?.SetTag("order.status", status?.ToString());
        try
        {
            return await operation(activity);
        }
        catch (Exception exception)
        {
            RecordError(activity, exception);
            throw;
        }
    }

    internal static void TagEvent(Activity? activity, OrderEvent change)
    {
        activity?.SetTag("order.id", change.OrderId);
        activity?.SetTag("order.event.id", change.EventId.ToString());
        activity?.SetTag("order.event.type", change.GetType().Name);
        if (change is OrderStatusChanged status)
        {
            activity?.SetTag("order.status", status.NewStatus.ToString());
            activity?.SetTag("order.previous_status", status.PreviousStatus.ToString());
        }
    }

    internal static void RecordError(Activity? activity, Exception exception)
    {
        activity?.SetStatus(ActivityStatusCode.Error);
        activity?.SetTag("error.type", exception.GetType().FullName);
    }
}
