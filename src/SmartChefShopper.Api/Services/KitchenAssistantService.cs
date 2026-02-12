using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using SmartChefShopper.Api.Data.Repositories;
using SmartChefShopper.Api.DTOs;

namespace SmartChefShopper.Api.Services;

/// <summary>
/// Chat-style kitchen assistant that knows about inventory and recipes.
/// Uses Gemini to suggest recipes and shopping guidance.
/// </summary>
public sealed class KitchenAssistantService : IKitchenAssistantService
{
    private readonly IInventoryRepository _inventoryRepository;
    private readonly IRecipeRepository _recipeRepository;
    private readonly IAiRecipeService _aiRecipeService;
    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _options;

    public KitchenAssistantService(
        IInventoryRepository inventoryRepository,
        IRecipeRepository recipeRepository,
        IAiRecipeService aiRecipeService,
        IHttpClientFactory httpClientFactory,
        IOptions<GeminiOptions> options)
    {
        _inventoryRepository = inventoryRepository;
        _recipeRepository = recipeRepository;
        _aiRecipeService = aiRecipeService;
        _httpClient = httpClientFactory.CreateClient(nameof(KitchenAssistantService));
        _options = options.Value;
    }

    public async Task<ChatResponseDto> GetReplyAsync(string userMessage, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(userMessage))
        {
            return new ChatResponseDto
            {
                Reply = "Ask me something about your fridge, pantry, or recipes."
            };
        }

        var inventory = await _inventoryRepository.GetAllAsync(ct);
        var recipes = await _recipeRepository.GetAllAsync(ct);

        // 1. Deterministic intents that don't need Gemini
        var lower = userMessage.Trim().ToLowerInvariant();

        // "how many eggs do I have", "how many X I have right now", etc.
        var howManyMatch = Regex.Match(lower, @"how many\s+([a-zA-Z\s]+?)\s+(do i have|i have|are in my fridge)");
        if (howManyMatch.Success)
        {
            var itemNameRaw = howManyMatch.Groups[1].Value.Trim();
            var normalized = NormalizeName(itemNameRaw);

            var total = inventory
                .Where(i => NormalizeName(i.ItemName) == normalized)
                .Sum(i => i.Quantity);

            var unit = inventory
                .FirstOrDefault(i => NormalizeName(i.ItemName) == normalized)?.Unit ?? string.Empty;

            var reply = total > 0
                ? $"You currently have {total} {unit?.Trim()} {itemNameRaw.Trim()}."
                : $"You don't have any {itemNameRaw.Trim()} in your inventory right now.";

            return new ChatResponseDto { Reply = reply };
        }

        // "ingredients for X", "what ingredients do I need for X", "what do I need for X"
        var ingredientsMatch = Regex.Match(lower, @"(ingredients (do i need|for)|what do i need for)\s+(.+)");
        if (ingredientsMatch.Success)
        {
            var dishName = ingredientsMatch.Groups[3].Value.Trim().TrimEnd('?', '.');
            var aiResult = await _aiRecipeService.GetIngredientsAsync(dishName, ct);

            if (aiResult.Ingredients.Count == 0)
            {
                return new ChatResponseDto
                {
                    Reply = $"I couldn't infer ingredients for \"{dishName}\". Please try a simpler dish name."
                };
            }

            var sb = new StringBuilder();
            sb.AppendLine($"Here are the typical ingredients for {dishName} (about 2 servings):");
            foreach (var ing in aiResult.Ingredients)
            {
                var qty = ing.Quantity > 0 ? $"{ing.Quantity} " : string.Empty;
                var unit = !string.IsNullOrWhiteSpace(ing.Unit) ? $"{ing.Unit} " : string.Empty;
                var notes = !string.IsNullOrWhiteSpace(ing.Notes) ? $" – {ing.Notes}" : string.Empty;
                sb.AppendLine($"- {qty}{unit}{ing.IngredientName}{notes}");
            }

            sb.AppendLine();
            sb.Append("You can copy these into the AI Recipe Ingredients section or save them as a recipe.");

            return new ChatResponseDto { Reply = sb.ToString() };
        }

        // If Gemini is not configured, fall back to a simple deterministic message
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return new ChatResponseDto
            {
                Reply = "I can answer basic inventory questions and list ingredients for a dish, but the full AI suggestions require configuring a Gemini API key."
            };
        }

        var inventorySummary = inventory
            .OrderBy(i => i.ExpiryDate)
            .ThenBy(i => i.ItemName)
            .Take(50)
            .Select(i => new
            {
                i.ItemName,
                i.Quantity,
                i.Unit,
                i.Category,
                i.ExpiryDate
            });

        var recipeSummary = recipes
            .OrderBy(r => r.RecipeName)
            .Take(50)
            .Select(r => new
            {
                r.Id,
                r.RecipeName,
                r.Description,
                r.Servings,
                r.PrepTimeMinutes,
                r.CookTimeMinutes
            });

        var systemContext = new StringBuilder();
        systemContext.AppendLine("You are Smart Chef, a helpful kitchen assistant.");
        systemContext.AppendLine("You know the user's current inventory and saved recipes.");
        systemContext.AppendLine("Tasks you can help with:");
        systemContext.AppendLine("- Suggest recipes that can be made mostly from current inventory.");
        systemContext.AppendLine("- Point out which ingredients are missing or low.");
        systemContext.AppendLine("- Suggest which items to buy to minimize waste.");
        systemContext.AppendLine();
        systemContext.AppendLine("Always answer briefly and clearly. Use bullet points when suggesting multiple recipes.");
        systemContext.AppendLine("Never ask the user to provide JSON or schemas; rely only on the inventory and recipes you are given.");

        var inventoryJson = JsonSerializer.Serialize(inventorySummary);
        var recipesJson = JsonSerializer.Serialize(recipeSummary);

        var prompt = $@"
{systemContext}

Current inventory (JSON):
{inventoryJson}

Saved recipes (JSON):
{recipesJson}

User message:
{userMessage}

Respond in plain text (no JSON).";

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

        if (!response.IsSuccessStatusCode)
        {
            if ((int)response.StatusCode == 429)
            {
                return new ChatResponseDto
                {
                    Reply = "The AI provider is temporarily rate-limiting requests. Please wait a few seconds and try again."
                };
            }

            var errorText = await response.Content.ReadAsStringAsync(ct);
            return new ChatResponseDto
            {
                Reply = $"I couldn't contact the AI service (status {(int)response.StatusCode}). Please try again soon."
            };
        }

        using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        var text = doc
            .RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return new ChatResponseDto
        {
            Reply = text ?? "I could not generate a response. Please try again."
        };
    }

    private static string NormalizeName(string name)
    {
        var n = name.Trim().ToLowerInvariant();
        // Very simple plural handling: eggs -> egg, tomatoes -> tomato, etc.
        if (n.EndsWith("es"))
        {
            n = n.Substring(0, n.Length - 2);
        }
        else if (n.EndsWith("s"))
        {
            n = n.Substring(0, n.Length - 1);
        }

        return n;
    }
}


