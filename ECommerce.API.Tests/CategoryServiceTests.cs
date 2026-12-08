using ECommerce.API.DTOs.Category;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Category;
using ECommerce.API.Services.Category;
using Moq;

namespace ECommerce.API.Tests;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repositoryMock;
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _repositoryMock = new Mock<ICategoryRepository>();
        _service = new CategoryService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllCategories()
    {
        var categories = new List<Category>
        {
            new() { CategoryId = 1, CategoryName = "Electronics" },
            new() { CategoryId = 2, CategoryName = "Books" }
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(categories);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCategory_WhenExists()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Category?)null);

        var result = await _service.GetByIdAsync(1);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_CreatesCategory_WhenNameIsUnique()
    {
        var dto = new CategoryCreateDto
        {
            CategoryName = "Electronics",
            Description = "Electronic products"
        };

        _repositoryMock
            .Setup(r => r.ExistsByNameAsync("Electronics", null))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category category) =>
            {
                category.CategoryId = 1;
                return category;
            });

        var result = await _service.CreateAsync(dto);

        Assert.Equal(1, result.CategoryId);
        Assert.Equal("Electronics", result.CategoryName);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task CreateAsync_ThrowsException_WhenNameAlreadyExists()
    {
        var dto = new CategoryCreateDto
        {
            CategoryName = "Electronics"
        };

        _repositoryMock
            .Setup(r => r.ExistsByNameAsync("Electronics", null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenCategoryNotFound()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Category?)null);

        var dto = new CategoryUpdateDto
        {
            CategoryName = "Updated Electronics",
            IsActive = true
        };

        var result = await _service.UpdateAsync(1, dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_WhenDeleted()
    {
        _repositoryMock
            .Setup(r => r.DeleteAsync(1))
            .ReturnsAsync(true);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);
    }
}