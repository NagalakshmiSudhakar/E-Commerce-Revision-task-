using ECommerce.API.DTOs.Product;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Product;

namespace ECommerce.API.Services.Product;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();

        return products.Select(MapToResponse).ToList();
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        return product == null ? null : MapToResponse(product);
    }

    public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
    {
        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
            throw new KeyNotFoundException("Category not found.");

        var productName = dto.ProductName.Trim();

        if (await _repository.ProductNameExistsAsync(productName))
            throw new InvalidOperationException("Product name already exists.");

        var product = new Models.Product
        {
            ProductName = productName,
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            IsActive = true
        };

        await _repository.AddAsync(product);
        await _repository.SaveChangesAsync();

        var createdProduct = await _repository.GetByIdAsync(product.ProductId);

        return MapToResponse(createdProduct!);
    }

    public async Task<bool> UpdateAsync(int id, ProductUpdateDto dto)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
            throw new KeyNotFoundException("Category not found.");

        var productName = dto.ProductName.Trim();

        if (await _repository.ProductNameExistsAsync(productName, id))
            throw new InvalidOperationException("Product name already exists.");

        product.ProductName = productName;
        product.Description = dto.Description?.Trim();
        product.Price = dto.Price;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;

        _repository.Update(product);
        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        _repository.Delete(product);
        await _repository.SaveChangesAsync();

        return true;
    }

    private static ProductResponseDto MapToResponse(Models.Product product)
    {
        return new ProductResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.CategoryName,
            IsActive = product.IsActive
        };
    }
}