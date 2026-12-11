
using ECommerce.API.DTOs.Category;
using ECommerce.API.Services.Category;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service)
    {
        _service = service;
    }

    // Public: View all categories
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _service.GetAllAsync();
        return Ok(categories);
    }

    // Public: View category details
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid category ID.");

        var category = await _service.GetByIdAsync(id);

        if (category is null)
            return NotFound("Category not found.");

        return Ok(category);
    }

    // Admin only: Create category
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CategoryCreateDto dto)
    {
        try
        {
            var category = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = category.CategoryId },
                category);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // Admin only: Update category
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CategoryUpdateDto dto)
    {
        if (id <= 0)
            return BadRequest("Invalid category ID.");

        try
        {
            var category = await _service.UpdateAsync(id, dto);

            if (category is null)
                return NotFound("Category not found.");

            return Ok(category);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // Admin only: Delete category
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid category ID.");

        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound("Category not found.");

        return NoContent();
    }
}
