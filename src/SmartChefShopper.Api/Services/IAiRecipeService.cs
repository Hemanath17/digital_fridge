using SmartChefShopper.Api.DTOs;

namespace SmartChefShopper.Api.Services;

public interface IAiRecipeService
{
    Task<AiRecipeIngredientsResponseDto> GetIngredientsAsync(string dishName, CancellationToken ct);
}


