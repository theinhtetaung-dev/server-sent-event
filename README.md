# Realtime Product CRUD with Server-Sent Events

This example uses ASP.NET Core, SQL Server, Entity Framework Core, MVC, and Server-Sent Events (SSE). A product change made in one browser is pushed to every other connected browser immediately.

## Projects

```text
server-sent-event.DataAccess   Scaffolded AppDbContext and TblProduct
server-sent-event.Domain       Product DTOs, validation, and business logic
server-sennt-event.WebAPI      CRUD API and multi-client SSE broadcasting
server-sent-event.MVC          Browser UI
```

## Database

The scaffolded model expects:

```text
Database: SSEDB
Table:    dbo.Tbl_Products
```

The default connection string uses Windows Authentication:

```text
Server=localhost;Database=SSEDB;Trusted_Connection=True;TrustServerCertificate=True;
```

Change `ConnectionStrings:SseDatabase` in `server-sennt-event.WebAPI/appsettings.json` if your SQL Server uses a different instance or authentication method.

## Run

Open two terminals from the repository root.

### 1. Web API

```powershell
dotnet run --project server-sennt-event.WebAPI --launch-profile http
```

API URL: `http://localhost:5235`

### 2. MVC UI

```powershell
dotnet run --project server-sent-event.MVC --launch-profile http
```

UI URL: `http://localhost:5277`

## Test realtime updates

1. Open `http://localhost:5277` in Chrome.
2. Open the same URL in Microsoft Edge.
3. Wait until both pages show **Live updates connected**.
4. Create, edit, or delete a product in either browser.
5. The other browser refreshes its product table automatically without a page reload.

## API endpoints

```text
GET    /api/products
GET    /api/products/{productId}
POST   /api/products
PUT    /api/products/{productId}
DELETE /api/products/{productId}
GET    /api/products/events
```

The `/api/products/events` endpoint keeps an HTTP connection open. After a successful create, update, or delete operation, the API broadcasts a `product-changed` event to every connected client.
