using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Models;

namespace Controllers;

[Authorize]
[ApiController]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private const string CacheKey = "inventory_all";

    private readonly LogiTrackContext _context;
    private readonly IMemoryCache _cache;

    public InventoryController(LogiTrackContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        if (_cache.TryGetValue(CacheKey, out List<InventoryItem>? cached) && cached is not null)
            return Ok(cached);

        var items = await _context.InventoryItems.AsNoTracking().ToListAsync();
        _cache.Set(CacheKey, items, TimeSpan.FromSeconds(30));

        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Add(InventoryItem item)
    {
        if (item is null)
            return BadRequest();

        await _context.InventoryItems.AddAsync(item);
        await _context.SaveChangesAsync();
        _cache.Remove(CacheKey);

        return Created($"/api/inventory/{item.ItemId}", item);
    }

    [Authorize(Roles = "Manager")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ItemId == id);

        if (item is null)
            return NotFound();

        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync();
        _cache.Remove(CacheKey);

        return NoContent();
    }
}