using RetailHub.Domain.Entities;

namespace RetailHub.Application.Interfaces.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(long id);

    Task<Product?> GetBySkuAsync(string sku);

    Task<IReadOnlyList<Product>> GetAllAsync();

    Task AddAsync(Product product);

    void Update(Product product);

    void Delete(Product product);

    Task<bool> CategoryExistsAsync(long categoryId);

    Task<bool> SaveChangesAsync();
}