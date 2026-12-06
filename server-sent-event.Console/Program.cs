const string sseEndpoint = "http://localhost:5190/api/notifications/stream";

Console.Write("Do you want to subscribe to live notifications? (yes/no): ");
string? answer = Console.ReadLine();

if (!string.Equals(answer?.Trim(), "yes", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("Subscription cancelled. Goodbye!");
    return;
}

try
{
    using var httpClient = new HttpClient();

    Console.WriteLine($"Connecting to {sseEndpoint}...");
    Console.WriteLine("Press Ctrl+C to stop.\n");

    using HttpResponseMessage response = await httpClient.GetAsync(
        sseEndpoint,
        HttpCompletionOption.ResponseHeadersRead);

    response.EnsureSuccessStatusCode();

    await using Stream responseStream = await response.Content.ReadAsStreamAsync();
    using var reader = new StreamReader(responseStream);

    while (await reader.ReadLineAsync() is { } line)
    {
        if (line.StartsWith("data: ", StringComparison.Ordinal))
        {
            string notification = line["data: ".Length..];
            Console.WriteLine($"Received: {notification}");
        }
    }

    Console.WriteLine("The server closed the connection.");
}
catch (HttpRequestException exception)
{
    Console.WriteLine($"Could not connect to the notification stream: {exception.Message}");
    Console.WriteLine("Make sure the API is running at http://localhost:5190.");
}
catch (IOException exception)
{
    Console.WriteLine($"The connection to the server was lost: {exception.Message}");
}

Console.WriteLine("Goodbye!");
