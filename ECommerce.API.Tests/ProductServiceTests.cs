
using ECommerce.API.DTOs.Product;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Product;
using ECommerce.API.Services.Product;
using Moq;

namespace ECommerce.API.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _service = new ProductService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts()
    {
        var products = new List<Product>
        {
            new()
            {
                ProductId = 1,
                ProductName = "Mouse",
                Price = 799,
                CategoryId = 1,
                Category = new Category { CategoryId = 1, CategoryName = "Electronics" }
            },
            new()
            {
                ProductId = 2,
                ProductName = "Keyboard",
                Price = 1200,
                CategoryId = 1,
                Category = new Category { CategoryId = 1, CategoryName = "Electronics" }
            }
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(products);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Mouse", result[0].ProductName);
        Assert.Equal("Electronics", result[0].CategoryName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProduct_WhenExists()
    {
        var product = CreateProduct();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Mouse", result.ProductName);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Product?)null);

        var result = await _service.GetByIdAsync(1);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_CreatesProduct_WhenValid()
    {
        var dto = new ProductCreateDto
        {
            ProductName = " Mouse ",
            Description = " Wireless mouse ",
            Price = 799,
            CategoryId = 1
        };

        _repositoryMock
            .Setup(r => r.CategoryExistsAsync(1))
            .ReturnsAsync(true);

        _repositoryMock
            .Setup(r => r.ProductNameExistsAsync("Mouse", null))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Returns(Task.CompletedTask);

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(() => new Product
            {
                ProductId = 1,
                ProductName = "Mouse",
                Description = "Wireless mouse",
                Price = 799,
                CategoryId = 1,
                IsActive = true,
                Category = new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            });

        var result = await _service.CreateAsync(dto);

        Assert.Equal(1, result.ProductId);
        Assert.Equal("Mouse", result.ProductName);
        Assert.Equal("Electronics", result.CategoryName);
        Assert.True(result.IsActive);

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ThrowsException_WhenCategoryNotFound()
    {
        var dto = new ProductCreateDto
        {
            ProductName = "Mouse",
            Price = 799,
            CategoryId = 99
        };

        _repositoryMock
            .Setup(r => r.CategoryExistsAsync(99))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ThrowsException_WhenProductNameAlreadyExists()
    {
        var dto = new ProductCreateDto
        {
            ProductName = "Mouse",
            Price = 799,
            CategoryId = 1
        };

        _repositoryMock
            .Setup(r => r.CategoryExistsAsync(1))
            .ReturnsAsync(true);

        _repositoryMock
            .Setup(r => r.ProductNameExistsAsync("Mouse", null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_ReturnsTrue_WhenProductExists()
    {
        var product = CreateProduct();

        var dto = new ProductUpdateDto
        {
            ProductName = "Gaming Mouse",
            Description = "Updated description",
            Price = 999,
            CategoryId = 1,
            IsActive = true
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _repositoryMock
            .Setup(r => r.CategoryExistsAsync(1))
            .ReturnsAsync(true);

        _repositoryMock
            .Setup(r => r.ProductNameExistsAsync("Gaming Mouse", 1))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _service.UpdateAsync(1, dto);

        Assert.True(result);
        Assert.Equal("Gaming Mouse", product.ProductName);
        Assert.Equal(999, product.Price);

        _repositoryMock.Verify(
            r => r.Update(product), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenProductNotFound()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Product?)null);

        var dto = new ProductUpdateDto
        {
            ProductName = "Gaming Mouse",
            Price = 999,
            CategoryId = 1
        };

        var result = await _service.UpdateAsync(1, dto);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_WhenProductExists()
    {
        var product = CreateProduct();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);

        _repositoryMock.Verify(
            r => r.Delete(product), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenProductNotFound()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Product?)null);

        var result = await _service.DeleteAsync(1);

        Assert.False(result);
    }

    private static Product CreateProduct()
    {
        return new Product
        {
            ProductId = 1,
            ProductName = "Mouse",
            Description = "Wireless mouse",
            Price = 799,
            CategoryId = 1,
            IsActive = true,
            Category = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            }
        };
    }
}
