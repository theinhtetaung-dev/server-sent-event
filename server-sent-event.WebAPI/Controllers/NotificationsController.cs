using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace server_sent_event.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    [HttpGet("stream")]
    public async Task StreamNotifications()
    {
        // These headers tell the browser that this response is an SSE stream.
        Response.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers.Connection = "keep-alive";

        CancellationToken cancellationToken = HttpContext.RequestAborted;
        int notificationNumber = 1;

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var notification = new
                {
                    id = notificationNumber,
                    message = $"This is notification number {notificationNumber}.",
                    sentAt = DateTime.Now.ToString("HH:mm:ss")
                };

                string json = JsonSerializer.Serialize(notification);

                // Every SSE message starts with "data:" and ends with a blank line.
                await Response.WriteAsync($"data: {json}\n\n", cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);

                notificationNumber++;
                await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // This is expected when the user closes the page or clicks Disconnect.
        }
    }
}
