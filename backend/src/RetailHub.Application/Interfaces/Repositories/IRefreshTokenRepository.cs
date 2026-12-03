using RetailHub.Domain.Entities;

namespace RetailHub.Application.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);

    Task AddAsync(RefreshToken refreshToken);

    void Update(RefreshToken refreshToken);

    Task<bool> SaveChangesAsync();

    Task<IReadOnlyList<RefreshToken>> GetByTokenFamilyIdAsync(
    Guid tokenFamilyId);
}