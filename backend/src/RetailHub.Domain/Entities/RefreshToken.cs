using RetailHub.Domain.Common;

namespace RetailHub.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public long UserId { get; set; }

    // SHA256 hash of the actual refresh token
    public string TokenHash { get; set; } = string.Empty;

    // Used to group tokens belonging to the same login session
    public Guid TokenFamilyId { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    // Hash of the replacement token
    public string? ReplacedByTokenHash { get; set; }

    public User User { get; set; } = null!;

    public byte[] RowVersion { get; set; } = [];
}