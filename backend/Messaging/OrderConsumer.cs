using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace OrderTracking.Messaging;

public sealed class OrderConsumer(IConnectionFactory factory, OrderSubscriptions subscriptions, ILogger<OrderConsumer> logger) : BackgroundService
{
    private readonly HashSet<Guid> processed = [];
    private readonly Queue<Guid> recent = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Order consumer disconnected");
                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
        }
    }

    private async Task ConsumeAsync(CancellationToken token)
    {
        await using var connection = await factory.CreateConnectionAsync(token);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: token);
        var disconnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        channel.ChannelShutdownAsync += (_, _) =>
        {
            disconnected.TrySetResult();
            return Task.CompletedTask;
        };
        await channel.QueueDeclareAsync(OrderStatusChanged.Queue, true, false, false, cancellationToken: token);
        await channel.BasicQosAsync(0, 16, false, token);
        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.UnregisteredAsync += (_, _) =>
        {
            disconnected.TrySetResult();
            return Task.CompletedTask;
        };
        consumer.ReceivedAsync += async (_, delivery) =>
        {
            try
            {
                var change = JsonSerializer.Deserialize<OrderStatusChanged>(delivery.Body.Span, OrderStatusChanged.Json);
                if (change is null || change.EventId == Guid.Empty || change.OrderId <= 0 ||
                    change.ChangedAt.Kind != DateTimeKind.Utc || change.PreviousStatus == change.NewStatus)
                {
                    throw new JsonException("Invalid status change");
                }

                if (!processed.Contains(change.EventId))
                {
                    logger.LogInformation("Received event {EventId} for order {OrderId}", change.EventId, change.OrderId);
                    subscriptions.Notify(change);
                    processed.Add(change.EventId);
                    recent.Enqueue(change.EventId);
                    if (recent.Count > 4096)
                    {
                        processed.Remove(recent.Dequeue());
                    }
                }
                await channel.BasicAckAsync(delivery.DeliveryTag, false, token);
            }
            catch (JsonException exception)
            {
                logger.LogWarning(exception, "Discarding invalid order event");
                await channel.BasicRejectAsync(delivery.DeliveryTag, false, token);
            }
            catch
            {
                disconnected.TrySetResult();
                throw;
            }
        };
        await channel.BasicConsumeAsync(OrderStatusChanged.Queue, false, consumer, token);
        await disconnected.Task.WaitAsync(token);
    }
}
