using RetailHub.Domain.Common;

namespace RetailHub.Domain.Entities;

public class Customer : BaseEntity
{
    public string FullName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}
