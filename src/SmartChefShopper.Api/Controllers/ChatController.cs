using Microsoft.AspNetCore.Mvc;
using SmartChefShopper.Api.DTOs;
using SmartChefShopper.Api.Services;

namespace SmartChefShopper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ChatController : ControllerBase
{
    private readonly IKitchenAssistantService _kitchenAssistantService;

    public ChatController(IKitchenAssistantService kitchenAssistantService)
    {
        _kitchenAssistantService = kitchenAssistantService;
    }

    /// <summary>
    /// Chat endpoint for the Smart Chef assistant. Sends a user message and gets a reply.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ChatResponseDto>> Post([FromBody] ChatRequestDto request, CancellationToken ct)
    {
        var result = await _kitchenAssistantService.GetReplyAsync(request.Message, ct);
        return Ok(result);
    }
}


