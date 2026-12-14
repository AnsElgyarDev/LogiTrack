using Microsoft.EntityFrameworkCore;
using Models;

namespace Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/orders", async (LogiTrackContext context) =>
        {
            var orders = await context.Orders.AsNoTracking().ToListAsync();
            return Results.Ok(orders);
        });

        app.MapGet("/api/orders/{id:int}", async (int id, LogiTrackContext context) =>
        {
            var order = await context.Orders
                .AsNoTracking()
                .Include(o => o.InventoryItems)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            return order is null ? Results.NotFound() : Results.Ok(order);
        });

        app.MapPost("/api/orders", async (Order order, LogiTrackContext context) =>
        {
            if (order is null)
                return Results.BadRequest();

            await context.Orders.AddAsync(order);
            await context.SaveChangesAsync();

            return Results.Created($"/api/orders/{order.OrderId}", order);
        });

        app.MapDelete("/api/orders/{id:int}", async (int id, LogiTrackContext context) =>
        {
            var order = await context.Orders.FirstOrDefaultAsync(o => o.OrderId == id);

            if (order is null)
                return Results.NotFound();

            context.Orders.Remove(order);
            await context.SaveChangesAsync();

            return Results.NoContent();
        });

        return app;
    }
}