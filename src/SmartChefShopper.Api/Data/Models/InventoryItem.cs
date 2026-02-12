namespace SmartChefShopper.Api.Data.Models;

public sealed class InventoryItem
{
    public int Id { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string? Unit { get; set; }
    public string? Category { get; set; }
    public DateTime ExpiryDate { get; set; }
    public DateTime DateAdded { get; set; }
}


