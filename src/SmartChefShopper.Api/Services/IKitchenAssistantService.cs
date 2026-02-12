using SmartChefShopper.Api.DTOs;

namespace SmartChefShopper.Api.Services;

public interface IKitchenAssistantService
{
    Task<ChatResponseDto> GetReplyAsync(string userMessage, CancellationToken ct);
}


