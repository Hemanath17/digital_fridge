namespace SmartChefShopper.Api.DTOs;

public sealed class GapAnalysisResultDto
{
    public int RecipeId { get; set; }
    public string RecipeName { get; set; } = string.Empty;

    public IReadOnlyList<ShoppingListItemDto> ShoppingList { get; set; } = Array.Empty<ShoppingListItemDto>();
}


