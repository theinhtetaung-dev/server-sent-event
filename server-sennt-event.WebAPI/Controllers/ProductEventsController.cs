using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using server_sent_event.Domain.Products;
using server_sennt_event.WebAPI.Realtime;

namespace server_sennt_event.WebAPI.Controllers;

[ApiController]
[Route("api/products/events")]
public sealed class ProductEventsController(ProductEventBroker eventBroker) : ControllerBase
{
    [HttpGet]
    public async Task Stream(CancellationToken cancellationToken)
    {
        Response.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers.Connection = "keep-alive";
        Response.Headers["X-Accel-Buffering"] = "no";

        ProductEventSubscription subscription = eventBroker.Subscribe();

        try
        {
            await Response.WriteAsync("event: connected\ndata: {}\n\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);

            await foreach (StreamProductEventsResponse productEvent in
                subscription.Reader.ReadAllAsync(cancellationToken))
            {
                string json = JsonSerializer.Serialize(productEvent);
                await Response.WriteAsync($"event: product-changed\ndata: {json}\n\n", cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // A browser tab disconnected. Its subscription is removed below.
        }
        finally
        {
            eventBroker.Unsubscribe(subscription.Id);
        }
    }
}
