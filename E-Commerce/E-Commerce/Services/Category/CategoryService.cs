using ECommerce.API.DTOs.Category;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Category;

namespace ECommerce.API.Services.Category;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();

        return categories.Select(c => new CategoryResponseDto
        {
            CategoryId = c.CategoryId,
            CategoryName = c.CategoryName,
            Description = c.Description,
            IsActive = c.IsActive
        }).ToList();
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null)
            return null;

        return MapToResponse(category);
    }

    public async Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto)
    {
        if (await _repository.ExistsByNameAsync(dto.CategoryName))
            throw new InvalidOperationException("Category name already exists.");

        var category = new ECommerce.API.Models.Category
        {
            CategoryName = dto.CategoryName.Trim(),
            Description = dto.Description?.Trim(),
            IsActive = true
        };

        var created = await _repository.CreateAsync(category);

        return MapToResponse(created);
    }

    public async Task<CategoryResponseDto?> UpdateAsync(int id, CategoryUpdateDto dto)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null)
            return null;

        if (await _repository.ExistsByNameAsync(dto.CategoryName, id))
            throw new InvalidOperationException("Category name already exists.");

        category.CategoryName = dto.CategoryName.Trim();
        category.Description = dto.Description?.Trim();
        category.IsActive = dto.IsActive;

        await _repository.UpdateAsync(category);

        return MapToResponse(category);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static CategoryResponseDto MapToResponse(ECommerce.API.Models.Category category)
    {
        return new CategoryResponseDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            IsActive = category.IsActive
        };
    }
}