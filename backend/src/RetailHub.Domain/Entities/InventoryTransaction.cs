using RetailHub.Domain.Common;
using RetailHub.Domain.Enums;

namespace RetailHub.Domain.Entities;

public class InventoryTransaction : BaseEntity
{
    public long ProductId { get; set; }

    public InventoryTransactionType TransactionType { get; set; }

    public int Quantity { get; set; }

    public string? ReferenceCode { get; set; }

    public long? CreatedBy { get; set; }

    public Product Product { get; set; } = null!;

    public User? User { get; set; }
}
