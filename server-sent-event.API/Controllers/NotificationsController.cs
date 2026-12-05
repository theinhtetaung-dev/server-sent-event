using Microsoft.AspNetCore.Mvc;

namespace server_sent_event.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    [HttpGet("stream")]
    public async Task StreamNotifications()
    {
        Response.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers.Connection = "keep-alive";

        CancellationToken cancellationToken = HttpContext.RequestAborted;
        int notificationNumber = 1;

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                string message = $"data: Notification {notificationNumber}\n\n";

                await Response.WriteAsync(message, cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);

                notificationNumber++;
                await Task.Delay(2000, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // The client disconnected. There is nothing else to send.
        }
    }
}
