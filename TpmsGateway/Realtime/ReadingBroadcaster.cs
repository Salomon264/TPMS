using System.Threading.Channels;
using TpmsGateway.Models;

namespace TpmsGateway.Realtime;

/// <summary>Рассылает новые показания всем подписчикам (WebSocket-клиентам).</summary>
public sealed class ReadingBroadcaster
{
    private readonly object _lock = new();
    private readonly List<Channel<TireReading>> _subscribers = new();

    public Subscription Subscribe()
    {
        var channel = Channel.CreateBounded<TireReading>(new BoundedChannelOptions(256)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true
        });

        lock (_lock) _subscribers.Add(channel);
        return new Subscription(this, channel);
    }

    public void Publish(TireReading reading)
    {
        lock (_lock)
        {
            foreach (var channel in _subscribers)
                channel.Writer.TryWrite(reading);
        }
    }

    private void Unsubscribe(Channel<TireReading> channel)
    {
        lock (_lock) _subscribers.Remove(channel);
        channel.Writer.TryComplete();
    }

    public sealed class Subscription(ReadingBroadcaster owner, Channel<TireReading> channel) : IDisposable
    {
        public ChannelReader<TireReading> Reader => channel.Reader;

        public void Dispose() => owner.Unsubscribe(channel);
    }
}
