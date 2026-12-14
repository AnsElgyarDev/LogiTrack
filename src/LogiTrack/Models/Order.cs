namespace Models;

public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime DatePlaced { get; set; }
    public List<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

    public void AddItem(InventoryItem inventoryItem)
    {
        if (inventoryItem is null)
            return;
        InventoryItems.Add(inventoryItem);
    }

    public void RemoveItem(int itemId)
    {
        var item = InventoryItems.Find(i => i.ItemId == itemId);
        if (item is null)
            return;
        InventoryItems.Remove(item);
    }

    public string GetOrderSummary() =>
        $"Order #{OrderId} for {CustomerName} | Items: {InventoryItems.Count} | Placed: {DatePlaced:d}";
}