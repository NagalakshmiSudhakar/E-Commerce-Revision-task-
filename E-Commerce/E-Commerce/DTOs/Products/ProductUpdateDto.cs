using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.DTOs.Product;

public class ProductUpdateDto
{
    [Required]
    [StringLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0.01, 9999999999999999.99)]
    public decimal Price { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    public bool IsActive { get; set; }
}