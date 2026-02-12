using System.ComponentModel.DataAnnotations;

namespace SmartChefShopper.Api.DTOs;

public sealed class RecipeIngredientDto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string IngredientName { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }

    [MaxLength(50)]
    public string? Unit { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public int? SortOrder { get; set; }
}


