using System.Data;
using Dapper;
using SmartChefShopper.Api.Data.Models;

namespace SmartChefShopper.Api.Data.Repositories;

public sealed class RecipeRepository : DapperRepositoryBase, IRecipeRepository
{
    public RecipeRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public Task<IReadOnlyList<Recipe>> GetAllAsync(CancellationToken ct)
    {
        const string sql = """
                           SELECT
                               Id,
                               RecipeName,
                               Description,
                               Instructions,
                               PrepTimeMinutes,
                               CookTimeMinutes,
                               Servings,
                               CreatedAt
                           FROM Recipes
                           ORDER BY RecipeName ASC;
                           """;

        return WithConnectionAsync<IReadOnlyList<Recipe>>(async connection =>
        {
            var rows = await connection.QueryAsync<Recipe>(
                new CommandDefinition(sql, parameters: null, cancellationToken: ct));

            return rows.AsList();
        });
    }

    public Task<(Recipe? Recipe, IReadOnlyList<RecipeIngredient> Ingredients)> GetByIdWithIngredientsAsync(int id, CancellationToken ct)
    {
        const string sql = """
                           SELECT
                               r.Id,
                               r.RecipeName,
                               r.Description,
                               r.Instructions,
                               r.PrepTimeMinutes,
                               r.CookTimeMinutes,
                               r.Servings,
                               r.CreatedAt,
                               ri.Id,
                               ri.RecipeId,
                               ri.IngredientName,
                               ri.Quantity,
                               ri.Unit,
                               ri.Notes,
                               ri.SortOrder
                           FROM Recipes r
                           LEFT JOIN RecipeIngredients ri ON r.Id = ri.RecipeId
                           WHERE r.Id = @id
                           ORDER BY COALESCE(ri.SortOrder, 0), ri.Id;
                           """;

        return WithConnectionAsync<(Recipe? Recipe, IReadOnlyList<RecipeIngredient> Ingredients)>(async connection =>
        {
            Recipe? recipe = null;
            var ingredientLookup = new List<RecipeIngredient>();

            await connection.QueryAsync<Recipe, RecipeIngredient?, Recipe>(
                new CommandDefinition(sql, new { id }, cancellationToken: ct),
                (r, ri) =>
                {
                    recipe ??= r;
                    if (ri is not null)
                    {
                        ingredientLookup.Add(ri);
                    }

                    return r;
                },
                splitOn: "Id");

            return (recipe, ingredientLookup);
        });
    }

    public Task<int> AddRecipeWithIngredientsAsync(Recipe recipe, IReadOnlyList<RecipeIngredient> ingredients, CancellationToken ct)
    {
        const string sql = """
                           INSERT INTO Recipes
                               (RecipeName, Description, Instructions, PrepTimeMinutes, CookTimeMinutes, Servings, CreatedAt)
                           VALUES
                               (@RecipeName, @Description, @Instructions, @PrepTimeMinutes, @CookTimeMinutes, @Servings, UTC_TIMESTAMP());

                           SELECT LAST_INSERT_ID();
                           """;

        return WithConnectionAsync(async connection =>
        {
            if (connection is not IDbConnection dbConnection)
            {
                throw new InvalidOperationException("Invalid DB connection.");
            }

            using var transaction = dbConnection.BeginTransaction();

            try
            {
                var recipeId = await connection.ExecuteScalarAsync<long>(
                    new CommandDefinition(sql, new
                    {
                        recipe.RecipeName,
                        recipe.Description,
                        recipe.Instructions,
                        recipe.PrepTimeMinutes,
                        recipe.CookTimeMinutes,
                        recipe.Servings
                    }, transaction: transaction, cancellationToken: ct));

                var insertIngredientSql = """
                                           INSERT INTO RecipeIngredients
                                               (RecipeId, IngredientName, Quantity, Unit, Notes, SortOrder)
                                           VALUES
                                               (@RecipeId, @IngredientName, @Quantity, @Unit, @Notes, @SortOrder);
                                           """;

                foreach (var ingredient in ingredients)
                {
                    await connection.ExecuteAsync(
                        new CommandDefinition(insertIngredientSql, new
                        {
                            RecipeId = (int)recipeId,
                            ingredient.IngredientName,
                            ingredient.Quantity,
                            ingredient.Unit,
                            ingredient.Notes,
                            ingredient.SortOrder
                        }, transaction: transaction, cancellationToken: ct));
                }

                transaction.Commit();

                return (int)recipeId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        });
    }
}


