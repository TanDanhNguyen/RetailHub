using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RetailHub.Application.DTOs.Products;
using RetailHub.Infrastructure.Persistence;
using RetailHub.IntegrationTests.Infrastructure;
using System.Net;
using System.Net.Http.Json;

namespace RetailHub.IntegrationTests.Products;

public class ProductApiTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;


    public ProductApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ShouldReturn200()
    {
        var response = await _client.GetAsync("/api/Product");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_WithInvalidId_ShouldReturn404()
    {
        var response = await _client.GetAsync(
            "/api/Product/999999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithValidData_ShouldReturn201()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var category = await ProductTestDataFactory
            .CreateCategoryAsync(dbContext);

        var request = new CreateProductRequest
        {
            SKU = $"TEST-{Guid.NewGuid():N}",
            Name = "Test Product",
            Description = "Integration Test",
            Price = 150000,
            StockQuantity = 20,
            CategoryId = category.Id
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Product", request);

        // Assert HTTP
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        // Assert Database
        var savedProduct = await dbContext.Products
            .FirstOrDefaultAsync(x => x.SKU == request.SKU);

        Assert.NotNull(savedProduct);
        Assert.Equal(request.Name, savedProduct.Name);
        Assert.Equal(request.Price, savedProduct.Price);
        Assert.Equal(request.StockQuantity, savedProduct.StockQuantity);
        Assert.Equal(category.Id, savedProduct.CategoryId);
    }

    [Fact]
    public async Task CreateProduct_WithDuplicateSku_ShouldReturn400()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var category = await ProductTestDataFactory
            .CreateCategoryAsync(dbContext);

        var existingProduct = ProductTestDataFactory.CreateProduct(
            category.Id,
            "SKU-DUPLICATE-001");

        dbContext.Products.Add(existingProduct);
        await dbContext.SaveChangesAsync();

        var request = new CreateProductRequest
        {
            SKU = "SKU-DUPLICATE-001",
            Name = "Duplicate Product",
            Description = "Testing duplicate SKU",
            Price = 200000,
            StockQuantity = 5,
            CategoryId = category.Id
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Product", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var productCount = await dbContext.Products
            .CountAsync(x => x.SKU == "SKU-DUPLICATE-001");

        Assert.Equal(1, productCount);
    }

    [Fact]
    public async Task CreateProduct_WithNegativePrice_ShouldReturn400()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var category = await ProductTestDataFactory
            .CreateCategoryAsync(dbContext);

        var request = new CreateProductRequest
        {
            SKU = $"TEST-{Guid.NewGuid():N}",
            Name = "Negative Price Product",
            Description = "Testing negative price",
            Price = -100,
            StockQuantity = 10,
            CategoryId = category.Id
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Product", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var productExists = await dbContext.Products
            .AnyAsync(x => x.SKU == request.SKU);

        Assert.False(productExists);
    }

    [Fact]
    public async Task CreateProduct_WithInvalidCategory_ShouldReturn400()
    {
        // Arrange
        var invalidCategoryId = 999999999L;

        var request = new CreateProductRequest
        {
            SKU = $"TEST-{Guid.NewGuid():N}",
            Name = "Invalid Category Product",
            Description = "Testing invalid category",
            Price = 100000,
            StockQuantity = 10,
            CategoryId = invalidCategoryId
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Product", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var productExists = await dbContext.Products
            .AnyAsync(x => x.SKU == request.SKU);

        Assert.False(productExists);
    }

    [Fact]
    public async Task UpdateProduct_WithInvalidId_ShouldReturn404()
    {
        // Arrange
        var invalidProductId = 999999999L;

        var request = new UpdateProductRequest
        {
            Name = "Updated Product",
            Description = "Testing update invalid product",
            Price = 200000,
            StockQuantity = 20,
            CategoryId = 1
        };

        // Act
        var response = await _client.PutAsJsonAsync(
            $"/api/Product/{invalidProductId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteProduct_WithInvalidId_ShouldReturn404()
    {
        // Arrange
        var invalidProductId = 999999999L;

        // Act
        var response = await _client.DeleteAsync(
            $"/api/Product/{invalidProductId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}