using System.Collections.Concurrent;
using System.Threading.Channels;
using server_sent_event.Domain.Products;

namespace server_sennt_event.WebAPI.Realtime;

public sealed class ProductEventBroker
{
    private readonly ConcurrentDictionary<Guid, Channel<StreamProductEventsResponse>> _subscribers = new();

    public ProductEventSubscription Subscribe()
    {
        Guid subscriptionId = Guid.NewGuid();
        Channel<StreamProductEventsResponse> channel = Channel.CreateUnbounded<StreamProductEventsResponse>();

        _subscribers.TryAdd(subscriptionId, channel);
        return new ProductEventSubscription(subscriptionId, channel.Reader);
    }

    public void Unsubscribe(Guid subscriptionId)
    {
        if (_subscribers.TryRemove(subscriptionId, out Channel<StreamProductEventsResponse>? channel))
        {
            channel.Writer.TryComplete();
        }
    }

    public void Publish(StreamProductEventsResponse productEvent)
    {
        foreach (Channel<StreamProductEventsResponse> channel in _subscribers.Values)
        {
            channel.Writer.TryWrite(productEvent);
        }
    }
}

public class ProductEventSubscription
{
    public ProductEventSubscription(
        Guid id,
        ChannelReader<StreamProductEventsResponse> reader)
    {
        Id = id;
        Reader = reader;
    }

    public Guid Id { get; set; }

    public ChannelReader<StreamProductEventsResponse> Reader { get; set; }
}
