using SmartChefShopper.Api.DTOs;

namespace SmartChefShopper.Api.Services;

public interface IGeminiClient
{
    Task<IReadOnlyList<ShoppingListItemDto>> GetShoppingListAsync(
        int recipeId,
        string recipeName,
        IReadOnlyList<ShoppingListItemDto> baselineItems,
        CancellationToken ct);
}


