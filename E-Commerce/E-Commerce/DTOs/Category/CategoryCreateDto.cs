using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.DTOs.Category;

public class CategoryCreateDto
{
    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}