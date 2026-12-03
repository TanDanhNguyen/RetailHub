using Microsoft.EntityFrameworkCore;
using RetailHub.Application.Interfaces.Repositories;
using RetailHub.Domain.Entities;
using RetailHub.Infrastructure.Persistence;

namespace RetailHub.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly ApplicationDbContext _dbContext;

    public RoleRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Role?> GetByNameAsync(string name)
    {
        return await _dbContext.Roles
            .FirstOrDefaultAsync(x => x.Name == name);
    }
}