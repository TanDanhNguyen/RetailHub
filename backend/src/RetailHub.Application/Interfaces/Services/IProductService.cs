using RetailHub.Application.DTOs.Products;

namespace RetailHub.Application.Interfaces.Services;

public interface IProductService
{
    Task<ProductResponse?> GetByIdAsync(long id);

    Task<IReadOnlyList<ProductResponse>> GetAllAsync();

    Task<ProductResponse> CreateAsync(
        CreateProductRequest request);

    Task<ProductResponse?> UpdateAsync(
        long id,
        UpdateProductRequest request);

    Task<bool> DeleteAsync(long id);
}