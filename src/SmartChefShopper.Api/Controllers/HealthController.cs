using Microsoft.AspNetCore.Mvc;

namespace SmartChefShopper.Api.Controllers;

/// <summary>
/// Health check endpoint to verify API is running
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Returns API health status
    /// </summary>
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow,
            service = "Smart Chef & Shopper API"
        });
    }
}

