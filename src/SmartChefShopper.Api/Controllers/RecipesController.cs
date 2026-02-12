using Microsoft.AspNetCore.Mvc;
using SmartChefShopper.Api.Data.Models;
using SmartChefShopper.Api.Data.Repositories;
using SmartChefShopper.Api.DTOs;
using SmartChefShopper.Api.Services;

namespace SmartChefShopper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class RecipesController : ControllerBase
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IGapAnalysisService _gapAnalysisService;

    public RecipesController(
        IRecipeRepository recipeRepository,
        IGapAnalysisService gapAnalysisService)
    {
        _recipeRepository = recipeRepository;
        _gapAnalysisService = gapAnalysisService;
    }

    /// <summary>
    /// Returns all recipes (without ingredients).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var recipes = await _recipeRepository.GetAllAsync(ct);
        return Ok(recipes);
    }

    /// <summary>
    /// Returns a recipe with its ingredients.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var (recipe, ingredients) = await _recipeRepository.GetByIdWithIngredientsAsync(id, ct);
        if (recipe is null)
        {
            return NotFound();
        }

        var dto = new RecipeWithIngredientsDto
        {
            Id = recipe.Id,
            RecipeName = recipe.RecipeName,
            Description = recipe.Description,
            Instructions = recipe.Instructions,
            PrepTimeMinutes = recipe.PrepTimeMinutes,
            CookTimeMinutes = recipe.CookTimeMinutes,
            Servings = recipe.Servings,
            Ingredients = ingredients
                .Select(i => new RecipeIngredientDto
                {
                    Id = i.Id,
                    IngredientName = i.IngredientName,
                    Quantity = i.Quantity,
                    Unit = i.Unit,
                    Notes = i.Notes,
                    SortOrder = i.SortOrder
                })
                .ToList()
        };

        return Ok(dto);
    }

    /// <summary>
    /// Creates a new recipe with its ingredients.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RecipeWithIngredientsDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var recipe = new Recipe
        {
            RecipeName = dto.RecipeName.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            Instructions = string.IsNullOrWhiteSpace(dto.Instructions) ? null : dto.Instructions.Trim(),
            PrepTimeMinutes = dto.PrepTimeMinutes,
            CookTimeMinutes = dto.CookTimeMinutes,
            Servings = dto.Servings
        };

        var ingredients = dto.Ingredients
            .Where(i => !string.IsNullOrWhiteSpace(i.IngredientName))
            .Select((i, index) => new RecipeIngredient
            {
                IngredientName = i.IngredientName.Trim(),
                Quantity = i.Quantity,
                Unit = string.IsNullOrWhiteSpace(i.Unit) ? null : i.Unit.Trim(),
                Notes = string.IsNullOrWhiteSpace(i.Notes) ? null : i.Notes.Trim(),
                SortOrder = i.SortOrder ?? index
            })
            .ToList();

        var id = await _recipeRepository.AddRecipeWithIngredientsAsync(recipe, ingredients, ct);

        var (created, createdIngredients) = await _recipeRepository.GetByIdWithIngredientsAsync(id, ct);
        if (created is null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Failed to create recipe.");
        }

        var result = new RecipeWithIngredientsDto
        {
            Id = created.Id,
            RecipeName = created.RecipeName,
            Description = created.Description,
            Instructions = created.Instructions,
            PrepTimeMinutes = created.PrepTimeMinutes,
            CookTimeMinutes = created.CookTimeMinutes,
            Servings = created.Servings,
            Ingredients = createdIngredients
                .Select(i => new RecipeIngredientDto
                {
                    Id = i.Id,
                    IngredientName = i.IngredientName,
                    Quantity = i.Quantity,
                    Unit = i.Unit,
                    Notes = i.Notes,
                    SortOrder = i.SortOrder
                })
                .ToList()
        };

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Performs a baseline gap analysis for a recipe against the current inventory.
    /// </summary>
    [HttpPost("{id:int}/gap-analysis")]
    public async Task<IActionResult> AnalyzeGap(int id, CancellationToken ct)
    {
        var result = await _gapAnalysisService.AnalyzeAsync(id, ct);
        return Ok(result);
    }
}


