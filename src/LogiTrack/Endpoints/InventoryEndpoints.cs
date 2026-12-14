using Microsoft.EntityFrameworkCore;
using Models;

namespace Endpoints;

public static class InventoryEndpoints
{
    public static IEndpointRouteBuilder MapInventoryEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/inventory", async (LogiTrackContext context) =>
        {
            var items = await context.InventoryItems.AsNoTracking().ToListAsync();
            return Results.Ok(items);
        });

        app.MapPost("/api/inventory", async (InventoryItem item, LogiTrackContext context) =>
        {
            if (item is null)
                return Results.BadRequest();

            await context.InventoryItems.AddAsync(item);
            await context.SaveChangesAsync();

            return Results.Created($"/api/inventory/{item.ItemId}", item);
        });

        app.MapDelete("/api/inventory/{id:int}", async (int id, LogiTrackContext context) =>
        {
            var item = await context.InventoryItems.FirstOrDefaultAsync(i => i.ItemId == id);

            if (item is null)
                return Results.NotFound();

            context.InventoryItems.Remove(item);
            await context.SaveChangesAsync();

            return Results.NoContent();
        });

        return app;
    }
}