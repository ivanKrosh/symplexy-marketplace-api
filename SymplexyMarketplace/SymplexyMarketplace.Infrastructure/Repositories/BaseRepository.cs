using Microsoft.EntityFrameworkCore;
using SymplexyMarketplace.Application.Ports;
using SymplexyMarketplace.Infrastructure.Persistence;

namespace SymplexyMarketplace.Infrastructure.Repositories;

public class BaseRepository<T>(SymplexyMarketplaceDbContext context) : IBaseRepository<T> where T : class
{
    public async Task<List<T>> GetAllAsync()
    {
        return await context.Set<T>()
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await context.Set<T>()
            .AddAsync(entity);
        
        await context.SaveChangesWithAuditingAsync();
    }

    public async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await context.Set<T>()
            .AddRangeAsync(entities);
        
        await context.SaveChangesWithAuditingAsync();
    }

    public async Task UpdateRangeAsync(IEnumerable<T> entities)
    {
        context.Set<T>()
            .UpdateRange(entities);
        
        await context.SaveChangesWithAuditingAsync();
    }
}