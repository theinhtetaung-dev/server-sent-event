# Server-Sent Events beginner example

This solution demonstrates a one-way, live connection from an ASP.NET Core Web API to a JavaScript UI.

## Project structure

```text
server-sent-event.WebAPI/   ASP.NET Core API that sends SSE messages
server-sent-event.UI/       HTML, CSS, and JavaScript user interface
```

## Run the example

### 1. Start the Web API

Open a terminal in the solution folder and run:

```powershell
dotnet run --project server-sent-event.WebAPI --launch-profile http
```

The SSE endpoint will be available at:

```text
http://localhost:5260/api/notifications/stream
```

### 2. Start the UI

Open a second terminal and run a simple static web server. For example, if Python is installed:

```powershell
python -m http.server 5500 --directory server-sent-event.UI
```

Then visit `http://localhost:5500` and click **Connect**.

> Do not open `index.html` directly from File Explorer. A local web server gives `fetch()` a normal HTTP origin and avoids browser restrictions.

## How it works

1. The UI calls the API with `fetch()`.
2. The API keeps the HTTP response open.
3. Every two seconds, the API writes one `data:` message and flushes it immediately.
4. JavaScript reads the response stream, parses each message, and adds a notification card to the page.
5. Clicking **Disconnect** cancels the request with `AbortController`.
