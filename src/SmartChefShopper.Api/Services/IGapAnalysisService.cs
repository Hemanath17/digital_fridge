using SmartChefShopper.Api.DTOs;

namespace SmartChefShopper.Api.Services;

public interface IGapAnalysisService
{
    Task<GapAnalysisResultDto> AnalyzeAsync(int recipeId, CancellationToken ct);
}


