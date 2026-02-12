using Microsoft.AspNetCore.Mvc;
using SmartChefShopper.Api.DTOs;
using SmartChefShopper.Api.Services;

namespace SmartChefShopper.Api.Controllers;

[ApiController]
[Route("api/ai/recipes")]
public sealed class AiRecipesController : ControllerBase
{
    private readonly IAiRecipeService _aiRecipeService;

    public AiRecipesController(IAiRecipeService aiRecipeService)
    {
        _aiRecipeService = aiRecipeService;
    }

    /// <summary>
    /// Given a dish name (e.g., ""apple pancakes""), returns a list of ingredients and quantities.
    /// </summary>
    [HttpPost("ingredients")]
    public async Task<ActionResult<AiRecipeIngredientsResponseDto>> GetIngredients(
        [FromBody] AiRecipeIngredientsRequestDto request,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.DishName))
        {
            return BadRequest("DishName is required.");
        }

        var result = await _aiRecipeService.GetIngredientsAsync(request.DishName, ct);
        return Ok(result);
    }
}


