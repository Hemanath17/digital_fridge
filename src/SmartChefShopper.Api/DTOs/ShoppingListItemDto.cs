namespace SmartChefShopper.Api.DTOs;

public sealed class ShoppingListItemDto
{
    public string IngredientName { get; set; } = string.Empty;

    public decimal RequiredQuantity { get; set; }
    public string? RequiredUnit { get; set; }

    public decimal AvailableQuantity { get; set; }
    public string? AvailableUnit { get; set; }

    public decimal MissingQuantity { get; set; }
    public string? MissingUnit { get; set; }

    public string? Notes { get; set; }
}


