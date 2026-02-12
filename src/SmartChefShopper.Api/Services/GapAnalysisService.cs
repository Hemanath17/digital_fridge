using SmartChefShopper.Api.Data.Repositories;
using SmartChefShopper.Api.DTOs;

namespace SmartChefShopper.Api.Services;

/// <summary>
/// Phase 2, Step 1: Baseline gap analysis logic (no AI yet).
/// Compares recipe ingredients with current inventory using exact name + unit matching.
/// </summary>
public sealed class GapAnalysisService : IGapAnalysisService
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IInventoryRepository _inventoryRepository;
    private readonly IGeminiClient _geminiClient;

    public GapAnalysisService(
        IRecipeRepository recipeRepository,
        IInventoryRepository inventoryRepository,
        IGeminiClient geminiClient)
    {
        _recipeRepository = recipeRepository;
        _inventoryRepository = inventoryRepository;
        _geminiClient = geminiClient;
    }

    public async Task<GapAnalysisResultDto> AnalyzeAsync(int recipeId, CancellationToken ct)
    {
        var (recipe, ingredients) = await _recipeRepository.GetByIdWithIngredientsAsync(recipeId, ct);
        if (recipe is null)
        {
            throw new InvalidOperationException($"Recipe with id {recipeId} was not found.");
        }

        var inventoryItems = await _inventoryRepository.GetAllAsync(ct);

        // Group inventory by normalized item name and unit for quick lookup
        var inventoryLookup = inventoryItems
            .GroupBy(i => new
            {
                Name = NormalizeName(i.ItemName),
                Unit = NormalizeUnit(i.Unit)
            })
            .ToDictionary(
                g => (g.Key.Name, g.Key.Unit),
                g => g.Sum(x => x.Quantity));

        var shoppingItems = new List<ShoppingListItemDto>();

        foreach (var ingredient in ingredients)
        {
            var normalizedName = NormalizeName(ingredient.IngredientName);
            var normalizedUnit = NormalizeUnit(ingredient.Unit);

            inventoryLookup.TryGetValue((normalizedName, normalizedUnit), out var availableQty);

            var requiredQty = ingredient.Quantity;
            var missingQty = requiredQty - availableQty;
            if (missingQty < 0)
            {
                missingQty = 0;
            }

            var item = new ShoppingListItemDto
            {
                IngredientName = ingredient.IngredientName,
                RequiredQuantity = requiredQty,
                RequiredUnit = ingredient.Unit,
                AvailableQuantity = availableQty,
                AvailableUnit = ingredient.Unit, // baseline assumes same unit
                MissingQuantity = missingQty,
                MissingUnit = ingredient.Unit,
                Notes = availableQty > 0 && missingQty > 0
                    ? "Partially available; quantities are compared using exact units only."
                    : availableQty <= 0
                        ? "Not available in inventory (exact name + unit match)."
                        : null
            };

            shoppingItems.Add(item);
        }

        // Let Gemini refine quantities and units if configured; otherwise use baseline.
        var refinedItems = await _geminiClient.GetShoppingListAsync(recipe.Id, recipe.RecipeName, shoppingItems, ct);

        return new GapAnalysisResultDto
        {
            RecipeId = recipe.Id,
            RecipeName = recipe.RecipeName,
            ShoppingList = refinedItems
        };
    }

    private static string NormalizeName(string name) =>
        name.Trim().ToLowerInvariant();

    private static string? NormalizeUnit(string? unit) =>
        string.IsNullOrWhiteSpace(unit) ? null : unit.Trim().ToLowerInvariant();
}


