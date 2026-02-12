namespace SmartChefShopper.Api.Data.Models;

public sealed class Recipe
{
    public int Id { get; set; }
    public string RecipeName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Instructions { get; set; }
    public int? PrepTimeMinutes { get; set; }
    public int? CookTimeMinutes { get; set; }
    public int? Servings { get; set; }
    public DateTime CreatedAt { get; set; }
}


