using System.Text.Json;
using RabbitMQ.Client;

namespace OrderTracking.Messaging;

public sealed class PublicationException(Exception cause) : Exception("Order change was committed but publication was not confirmed.", cause);

public sealed class OrderPublisher(IConnectionFactory factory) : IAsyncDisposable
{
    private readonly SemaphoreSlim gate = new(1);
    private IConnection? connection;
    private IChannel? channel;

    public async Task PublishAsync(OrderEvent change)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var token = timeout.Token;
        try
        {
            await gate.WaitAsync(token);
            try
            {
                if (connection?.IsOpen != true)
                {
                    if (connection is not null)
                    {
                        await connection.DisposeAsync();
                    }

                    connection = await factory.CreateConnectionAsync(token);
                }
                if (channel?.IsOpen != true)
                {
                    if (channel is not null)
                    {
                        await channel.DisposeAsync();
                    }

                    channel = await connection.CreateChannelAsync(new CreateChannelOptions(true, true), token);
                }
                await channel.QueueDeclareAsync(OrderEvent.Queue, true, false, false, cancellationToken: token);
                var properties = new BasicProperties { Persistent = true, ContentType = "application/json", Type = change.GetType().Name, MessageId = change.EventId.ToString() };
                await channel.BasicPublishAsync("", OrderEvent.Queue, true, properties,
                    JsonSerializer.SerializeToUtf8Bytes(change, change.GetType(), OrderEvent.Json), token);
            }
            finally
            {
                gate.Release();
            }
        }
        catch (Exception exception)
        {
            throw new PublicationException(exception);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (channel is not null)
        {
            await channel.DisposeAsync();
        }

        if (connection is not null)
        {
            await connection.DisposeAsync();
        }

        gate.Dispose();
    }
}
