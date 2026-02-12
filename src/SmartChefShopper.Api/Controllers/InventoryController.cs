using Microsoft.AspNetCore.Mvc;
using SmartChefShopper.Api.Data.Models;
using SmartChefShopper.Api.Data.Repositories;
using SmartChefShopper.Api.DTOs;

namespace SmartChefShopper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class InventoryController : ControllerBase
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryController(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    /// <summary>
    /// Returns all inventory items ordered by ExpiryDate then ItemName.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var items = await _inventoryRepository.GetAllAsync(ct);
        return Ok(items);
    }

    /// <summary>
    /// Returns inventory items expiring within the next N days (including today).
    /// </summary>
    [HttpGet("expiring")]
    public async Task<IActionResult> GetExpiring([FromQuery] int days = 7, CancellationToken ct = default)
    {
        var items = await _inventoryRepository.GetExpiringAsync(days, ct);
        return Ok(items);
    }

    /// <summary>
    /// Adds a new inventory item.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] InventoryItemDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var entity = new InventoryItem
        {
            ItemName = dto.ItemName.Trim(),
            Quantity = dto.Quantity,
            Unit = string.IsNullOrWhiteSpace(dto.Unit) ? null : dto.Unit.Trim(),
            Category = string.IsNullOrWhiteSpace(dto.Category) ? null : dto.Category.Trim(),
            ExpiryDate = dto.ExpiryDate.Date
        };

        var id = await _inventoryRepository.AddAsync(entity, ct);
        var created = await _inventoryRepository.GetByIdAsync(id, ct);

        return CreatedAtAction(nameof(GetAll), new { id }, created);
    }

    /// <summary>
    /// Updates an existing inventory item.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] InventoryItemDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var existing = await _inventoryRepository.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound();
        }

        existing.ItemName = dto.ItemName.Trim();
        existing.Quantity = dto.Quantity;
        existing.Unit = string.IsNullOrWhiteSpace(dto.Unit) ? null : dto.Unit.Trim();
        existing.Category = string.IsNullOrWhiteSpace(dto.Category) ? null : dto.Category.Trim();
        existing.ExpiryDate = dto.ExpiryDate.Date;

        var updated = await _inventoryRepository.UpdateAsync(existing, ct);
        if (!updated)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Failed to update inventory item.");
        }

        return NoContent();
    }

    /// <summary>
    /// Deletes an inventory item.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var existing = await _inventoryRepository.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound();
        }

        var deleted = await _inventoryRepository.DeleteAsync(id, ct);
        if (!deleted)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete inventory item.");
        }

        return NoContent();
    }
}


