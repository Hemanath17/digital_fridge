using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SmartChefShopper.Api.DTOs;

namespace SmartChefShopper.Api.Services;

/// <summary>
/// Gemini client for unit-aware gap analysis.
/// Uses Gemini 2.5 Flash-Lite and expects a strict JSON response matching ShoppingListItemDto[].
/// </summary>
public sealed class GeminiClient : IGeminiClient
{
    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _options;

    public GeminiClient(HttpClient httpClient, IOptions<GeminiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<ShoppingListItemDto>> GetShoppingListAsync(
        int recipeId,
        string recipeName,
        IReadOnlyList<ShoppingListItemDto> baselineItems,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            // Gemini not configured – return baseline result unchanged.
            return baselineItems;
        }

        var prompt = BuildPrompt(recipeId, recipeName, baselineItems);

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

        // Expect JSON-only response containing an array of ShoppingListItem-like objects
        // in the first candidate's first part.
        var text = doc
            .RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        if (string.IsNullOrWhiteSpace(text))
        {
            return baselineItems;
        }

        // The model is instructed to respond with pure JSON.
        var items = JsonSerializer.Deserialize<List<ShoppingListItemDto>>(text, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return items is { Count: > 0 } ? items : baselineItems;
    }

    private static string BuildPrompt(
        int recipeId,
        string recipeName,
        IReadOnlyList<ShoppingListItemDto> baselineItems)
    {
        var baselineJson = JsonSerializer.Serialize(baselineItems, new JsonSerializerOptions
        {
            WriteIndented = false
        });

        return $@"
You are an expert kitchen assistant helping with grocery planning.

The system has already computed a baseline comparison between a recipe and the current fridge inventory.
The baseline items are shown as JSON below, where:
- RequiredQuantity/RequiredUnit: amount needed by the recipe.
- AvailableQuantity/AvailableUnit: amount currently in the fridge.
- MissingQuantity/MissingUnit: naive difference (no unit conversion yet).

Your tasks:
1. Perform proper unit normalization and conversions (kg/g, lb/g, L/ml, cup/ml, tbsp/tsp/ml, etc.).
2. If units differ between required and available quantities, convert them into a consistent unit system.
3. Compute accurate MissingQuantity and MissingUnit in a normalized, human-friendly unit.
4. If you must make density assumptions (e.g., '1 cup flour'), note these in the Notes field.
5. If the inventory fully covers an ingredient, set MissingQuantity to 0.

Important:
- Return ONLY a JSON array of objects, with NO extra commentary.
- Each object must match this shape exactly:
  [
    {{
      ""ingredientName"": ""string"",
      ""requiredQuantity"": number,
      ""requiredUnit"": ""string or null"",
      ""availableQuantity"": number,
      ""availableUnit"": ""string or null"",
      ""missingQuantity"": number,
      ""missingUnit"": ""string or null"",
      ""notes"": ""string or null""
    }}
  ]

Recipe id: {recipeId}
Recipe name: {recipeName}

Baseline items JSON:
{baselineJson}";
    }
}


