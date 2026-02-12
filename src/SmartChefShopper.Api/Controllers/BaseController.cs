using Microsoft.AspNetCore.Mvc;

namespace SmartChefShopper.Api.Controllers;

/// <summary>
/// Base controller class for common functionality
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    // Common controller logic can be added here
}

