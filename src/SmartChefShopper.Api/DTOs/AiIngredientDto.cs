namespace SmartChefShopper.Api.DTOs;

public sealed class AiIngredientDto
{
    public string IngredientName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string? Unit { get; set; }
    public string? Notes { get; set; }
}


