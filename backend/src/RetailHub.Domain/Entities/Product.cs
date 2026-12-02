using RetailHub.Domain.Common;

namespace RetailHub.Domain.Entities;

public class Product : BaseEntity
{
    public long CategoryId { get; set; }

    public string SKU { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;

    public byte[] RowVersion { get; set; } = [];

    public Category Category { get; set; } = null!;
}
