using ECommerce.API.Models;

namespace ECommerce.API.Repositories.Category;

public interface ICategoryRepository
{
    Task<List<Models.Category>> GetAllAsync();

    Task<Models.Category?> GetByIdAsync(int id);

    Task<Models.Category> CreateAsync(Models.Category category);

    Task<bool> UpdateAsync(Models.Category category);

    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsByNameAsync(string categoryName, int? excludeCategoryId = null);
}