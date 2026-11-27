using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace OrderTracking.Messaging;

public sealed class OrderSubscriptions
{
    private readonly Dictionary<long, HashSet<Channel<OrderEvent>>> listeners = [];

    public async IAsyncEnumerable<OrderEvent?> Listen(long orderId,
        [EnumeratorCancellation] CancellationToken token)
    {
        var channel = Channel.CreateBounded<OrderEvent>(new BoundedChannelOptions(32)
        {
            SingleReader = true,
            FullMode = BoundedChannelFullMode.DropOldest
        });
        lock (listeners)
        {
            if (!listeners.TryGetValue(orderId, out var group))
            {
                listeners[orderId] = group = [];
            }

            group.Add(channel);
        }
        try
        {
            yield return null;
            while (!token.IsCancellationRequested)
            {
                using var heartbeat = CancellationTokenSource.CreateLinkedTokenSource(token);
                heartbeat.CancelAfter(TimeSpan.FromSeconds(15));
                OrderEvent? change = null;
                try
                {
                    change = await channel.Reader.ReadAsync(heartbeat.Token);
                }
                catch (OperationCanceledException) when (!token.IsCancellationRequested) { }
                yield return change;
            }
        }
        finally
        {
            lock (listeners)
            {
                var group = listeners[orderId];
                group.Remove(channel);
                if (group.Count == 0)
                {
                    listeners.Remove(orderId);
                }
            }
        }
    }

    public void Notify(OrderEvent change)
    {
        lock (listeners)
        {
            if (listeners.TryGetValue(change.OrderId, out var group))
            {
                foreach (var channel in group)
                {
                    channel.Writer.TryWrite(change);
                }
            }
        }
    }
}
