using ECommerce.API.Models;

namespace ECommerce.API.Repositories.Product;

public interface IProductRepository
{
    Task<List<Models.Product>> GetAllAsync();

    Task<Models.Product?> GetByIdAsync(int id);

    Task AddAsync(Models.Product product);

    void Update(Models.Product product);

    void Delete(Models.Product product);

    Task<bool> CategoryExistsAsync(int categoryId);

    Task<bool> ProductNameExistsAsync(string productName, int? excludeProductId = null);

    Task SaveChangesAsync();
}