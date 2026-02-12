using SmartChefShopper.Api.Data.Models;

namespace SmartChefShopper.Api.Data.Repositories;

public interface IRecipeRepository
{
    Task<IReadOnlyList<Recipe>> GetAllAsync(CancellationToken ct);
    Task<(Recipe? Recipe, IReadOnlyList<RecipeIngredient> Ingredients)> GetByIdWithIngredientsAsync(int id, CancellationToken ct);
    Task<int> AddRecipeWithIngredientsAsync(Recipe recipe, IReadOnlyList<RecipeIngredient> ingredients, CancellationToken ct);
}


