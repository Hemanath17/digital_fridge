namespace SmartChefShopper.Api.DTOs;

public sealed class AiRecipeIngredientsResponseDto
{
    public string DishName { get; set; } = string.Empty;
    public IReadOnlyList<AiIngredientDto> Ingredients { get; set; } = Array.Empty<AiIngredientDto>();
}


