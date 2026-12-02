using RetailHub.Application.DTOs.Products;
using RetailHub.Application.Interfaces.Repositories;
using RetailHub.Application.Interfaces.Services;
using RetailHub.Domain.Entities;

namespace RetailHub.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductResponse?> GetByIdAsync(long id)
    {
        var product = await _repository.GetByIdAsync(id);

        return product == null ? null : MapToResponse(product);
    }

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();

        return products.Select(MapToResponse).ToList();
    }

    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request)
    {
        // 1. Check duplicate SKU
        var existingProduct = await _repository.GetBySkuAsync(request.SKU);

        if (existingProduct != null)
        {
            throw new InvalidOperationException(
                "Product SKU already exists.");
        }

        // 2. Check Category
        var categoryExists = await _repository.CategoryExistsAsync(
            request.CategoryId);

        if (!categoryExists)
        {
            throw new InvalidOperationException(
                "Category does not exist.");
        }

        // 3. Validate business rules
        if (request.Price <= 0)
        {
            throw new InvalidOperationException(
                "Product price must be greater than zero.");
        }

        if (request.StockQuantity < 0)
        {
            throw new InvalidOperationException(
                "Stock quantity cannot be negative.");
        }

        // 4. Create Entity
        var product = new Product
        {
            SKU = request.SKU.Trim(),
            Name = request.Name.Trim(),
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CategoryId = request.CategoryId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // 5. Save
        await _repository.AddAsync(product);

        var saved = await _repository.SaveChangesAsync();

        if (!saved)
        {
            throw new InvalidOperationException(
                "Could not create product.");
        }

        // 6. Return response
        var createdProduct = await _repository.GetByIdAsync(product.Id);

        return MapToResponse(createdProduct!);
    }

    public async Task<ProductResponse?> UpdateAsync(
        long id,
        UpdateProductRequest request)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
        {
            return null;
        }

        var categoryExists = await _repository.CategoryExistsAsync(
            request.CategoryId);

        if (!categoryExists)
        {
            throw new InvalidOperationException(
                "Category does not exist.");
        }

        if (request.Price <= 0)
        {
            throw new InvalidOperationException(
                "Product price must be greater than zero.");
        }

        if (request.StockQuantity < 0)
        {
            throw new InvalidOperationException(
                "Stock quantity cannot be negative.");
        }

        product.Name = request.Name.Trim();
        product.Description = request.Description;
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.CategoryId = request.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        _repository.Update(product);

        await _repository.SaveChangesAsync();

        var updatedProduct = await _repository.GetByIdAsync(id);

        return MapToResponse(updatedProduct!);
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
        {
            return false;
        }

        _repository.Delete(product);

        return await _repository.SaveChangesAsync();
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            SKU = product.SKU,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            IsActive = product.IsActive,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? string.Empty,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}