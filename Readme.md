والـ README:

# LogiTrack

Order Management API for LogiTrack, a logistics platform. Microsoft Back-End Developer capstone.

## Stack
- ASP.NET Core Web API on .NET 10
- EF Core with SQLite
- ASP.NET Identity with JWT bearer auth
- IMemoryCache for read caching
- Swagger for API docs

## Run
dotnet restore
dotnet ef database update
dotnet run

Then open /swagger.

## Endpoints
POST /api/auth/register and /api/auth/login (open)
GET, POST /api/inventory; DELETE /api/inventory/{id}
GET /api/orders; GET /api/orders/{id}; POST /api/orders; DELETE /api/orders/{id}

All inventory and order routes require a JWT. The DELETE routes require the Manager role.

## Structure
- Models: InventoryItem, Order, ApplicationUser
- Data: LogiTrackContext
- Controllers: InventoryController, OrderController, AuthController

## Design notes
- Order to InventoryItem is one-to-many, loaded with Include.
- Reads use AsNoTracking.
- The inventory list is cached for 30 seconds and the cache is cleared on create and delete.
- Passwords are hashed by Identity; the API returns a JWT from login.