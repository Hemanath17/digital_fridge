using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SmartChefShopper.Api.DTOs;

namespace SmartChefShopper.Api.Services;

/// <summary>
/// Uses Gemini to turn a free-text dish name (e.g., "apple pancakes")
/// into a structured list of ingredients and quantities.
/// </summary>
public sealed class AiRecipeService : IAiRecipeService
{
    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _options;

    public AiRecipeService(IHttpClientFactory httpClientFactory, IOptions<GeminiOptions> options)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(AiRecipeService));
        _options = options.Value;
    }

    public async Task<AiRecipeIngredientsResponseDto> GetIngredientsAsync(string dishName, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dishName))
        {
            throw new ArgumentException("Dish name is required.", nameof(dishName));
        }

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return new AiRecipeIngredientsResponseDto
            {
                DishName = dishName,
                Ingredients = Array.Empty<AiIngredientDto>()
            };
        }

        var prompt = BuildPrompt(dishName);

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        var requestUri = $"{_options.Endpoint}/{_options.Model}:generateContent?key={_options.ApiKey}";

        using var response = await _httpClient.PostAsJsonAsync(requestUri, requestBody, cancellationToken: ct);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        var text = doc
            .RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        if (string.IsNullOrWhiteSpace(text))
        {
            return new AiRecipeIngredientsResponseDto
            {
                DishName = dishName,
                Ingredients = Array.Empty<AiIngredientDto>()
            };
        }

        // Some models may wrap JSON in markdown fences or extra commentary.
        // Try to extract the JSON array substring safely.
        string ExtractJsonArray(string raw)
        {
            var trimmed = raw.Trim();
            var start = trimmed.IndexOf('[');
            var end = trimmed.LastIndexOf(']');
            if (start >= 0 && end > start)
            {
                return trimmed.Substring(start, end - start + 1);
            }

            return trimmed;
        }

        var json = ExtractJsonArray(text);

        List<AiIngredientDto> ingredients;
        try
        {
            ingredients = JsonSerializer.Deserialize<List<AiIngredientDto>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<AiIngredientDto>();
        }
        catch (JsonException)
        {
            // If parsing fails, fall back gracefully instead of throwing 500.
            ingredients = new List<AiIngredientDto>();
        }

        return new AiRecipeIngredientsResponseDto
        {
            DishName = dishName,
            Ingredients = ingredients
        };
    }

    private static string BuildPrompt(string dishName)
    {
        return $@"
You are a professional chef.

Given only the dish name, list the core food ingredients required to cook that dish for 2 servings.

Rules:
- Include only food ingredients (no water if optional, no cookware or tools).
- Include quantities and units for each ingredient (e.g., 200 g, 2 pcs, 250 ml).
- Prefer metric units (g, ml, pcs).
- If an exact quantity is unclear, choose a reasonable typical value and mention that in notes.

Return ONLY a JSON array like:
[
  {{
    ""ingredientName"": ""string"",
    ""quantity"": number,
    ""unit"": ""string or null"",
    ""notes"": ""string or null""
  }}
]

Dish name: ""{dishName}""
";
    }
}


