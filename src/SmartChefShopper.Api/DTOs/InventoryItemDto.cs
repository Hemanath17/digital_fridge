using System.ComponentModel.DataAnnotations;

namespace SmartChefShopper.Api.DTOs;

public sealed class InventoryItemDto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string ItemName { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }

    [MaxLength(50)]
    public string? Unit { get; set; }

    [MaxLength(100)]
    public string? Category { get; set; }

    [Required]
    public DateTime ExpiryDate { get; set; }
}


