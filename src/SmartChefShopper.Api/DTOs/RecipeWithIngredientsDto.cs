using System.ComponentModel.DataAnnotations;

namespace SmartChefShopper.Api.DTOs;

public sealed class RecipeWithIngredientsDto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string RecipeName { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public string? Instructions { get; set; }

    [Range(0, int.MaxValue)]
    public int? PrepTimeMinutes { get; set; }

    [Range(0, int.MaxValue)]
    public int? CookTimeMinutes { get; set; }

    [Range(1, int.MaxValue)]
    public int? Servings { get; set; }

    public List<RecipeIngredientDto> Ingredients { get; set; } = new();
}


