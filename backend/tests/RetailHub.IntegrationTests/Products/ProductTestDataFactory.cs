using RetailHub.Application.DTOs.Products;
using RetailHub.Domain.Entities;
using RetailHub.Infrastructure.Persistence;
using RetailHub.IntegrationTests.Infrastructure;
using System.Net;

namespace RetailHub.IntegrationTests.Products;

public static class ProductTestDataFactory
{

    public static async Task<Category> CreateCategoryAsync(
        ApplicationDbContext dbContext)
    {
        var category = new Category
        {
            Name = $"Test Category {Guid.NewGuid():N}",
            Description = "Category for integration testing",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Categories.Add(category);

        await dbContext.SaveChangesAsync();

        return category;
    }

    public static Product CreateProduct(
        long categoryId,
        string? sku = null)
    {
        return new Product
        {
            CategoryId = categoryId,
            SKU = sku ?? $"TEST-{Guid.NewGuid():N}",
            Name = "Integration Test Product",
            Description = "Product for integration testing",
            Price = 100000,
            StockQuantity = 10,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

}