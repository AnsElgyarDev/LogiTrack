using Microsoft.EntityFrameworkCore;
using Models;

public class LogiTrackContext : DbContext
{
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    
    public LogiTrackContext() { }
    public LogiTrackContext(DbContextOptions<LogiTrackContext> options) : base(options) { }
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
            options.UseSqlite("Data Source=logitrack.db");
    }

}
