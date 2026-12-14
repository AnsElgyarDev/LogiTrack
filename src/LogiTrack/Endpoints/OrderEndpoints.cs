using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Endpoints;

public class OrderEndpoints
{
    public IEndpointRouteBuilder MapOrderEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/orders", async (LogiTrackContext context) =>
        {
            return await context.Orders
            .AsNoTracking()
            .Select(order => order.GetOrderSummary())
            .ToListAsync();
        });

        app.MapGet("/api/orders/{id:int}", async (LogiTrackContext context, int id) =>
        {
           await context.Orders
           .AsNoTracking()
           .Include(order=>order.InventoryItems)
           .Select(order=> order.GetOrderSummary())
           .ToListAsync();
        });

        app.MapPost("/api/orders", async (LogiTrackContext context, Order order) =>
        {
            if(order is not null)
                await context.Orders.AddAsync(order);   
        });

        app.MapDelete("api/orders/{id:int}", async (LogiTrackContext context, int id) =>
        {
            var order = await context.Orders.
            FirstOrDefaultAsync(order => order.OrderId == id);
            
            if(order is not null)
                context.Remove(order);
        });
        
        return app;
    }
}