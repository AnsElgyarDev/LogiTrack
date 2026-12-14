using System.ComponentModel.DataAnnotations;
namespace Models;


public class InventoryItem
{
    [Key]
    public int ItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Location { get; set; } = string.Empty;

    public string DisplayInfo() => $"Item: {Name} | Quantity: {Quantity} | Location: {Location}";
}