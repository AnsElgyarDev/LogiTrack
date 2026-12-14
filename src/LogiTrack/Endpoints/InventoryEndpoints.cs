using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Endpoints;

public static class InventoryEndpoints
{
    public static IEndpointRouteBuilder MapInventoryEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("api/inventory", async (LogiTrackContext context) =>
        {
            return await context.InventoryItems.AsNoTracking().Select(item=> item.DisplayInfo()).ToListAsync();
        });

        app.MapPost("api/inventory", async (InventoryItem item, LogiTrackContext context) =>
        {
            if(item is not null)
                await context.InventoryItems.AddAsync(item);
        });

        app.MapDelete("app/inventory/{id:int}", async (int id, LogiTrackContext context) =>
        {
            var item = await context.InventoryItems.FirstOrDefaultAsync(item=> item.ItemId == id);
            if(item is not null)
                context.InventoryItems.Remove(item);
        });
        
        return app;
    }
}