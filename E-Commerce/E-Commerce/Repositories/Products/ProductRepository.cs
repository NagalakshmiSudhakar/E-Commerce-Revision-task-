using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Repositories.Product;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Models.Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .ToListAsync();
    }

    public async Task<Models.Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task AddAsync(Models.Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public void Update(Models.Product product)
    {
        _context.Products.Update(product);
    }

    public void Delete(Models.Product product)
    {
        _context.Products.Remove(product);
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _context.Categories
            .AnyAsync(c => c.CategoryId == categoryId);
    }

    public async Task<bool> ProductNameExistsAsync(
        string productName,
        int? excludeProductId = null)
    {
        return await _context.Products.AnyAsync(p =>
            p.ProductName == productName &&
            (excludeProductId == null ||
             p.ProductId != excludeProductId));
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}