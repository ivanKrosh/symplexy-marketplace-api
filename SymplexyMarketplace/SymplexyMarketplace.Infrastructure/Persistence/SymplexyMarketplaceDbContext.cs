using Microsoft.EntityFrameworkCore;
using SymplexyMarketplace.Application.Models;
using SymplexyMarketplace.Application.Platforms.Models;

namespace SymplexyMarketplace.Infrastructure.Persistence;

public class SymplexyMarketplaceDbContext(DbContextOptions<SymplexyMarketplaceDbContext> options): 
    DbContext(options)
{
    public DbSet<Platform> Platforms { get; set; }
    
    public DbSet<SearchFunction> SearchFunctions { get; set; }
    
    public DbSet<SearchCategory> SearchCategories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SymplexyMarketplaceDbContext).Assembly);
    }

    public async Task SaveChangesWithAuditingAsync()
    {
        var modifiedEntries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified)
            .Select(e => e.Entity).OfType<AuditableModel>();

        foreach (var entity in modifiedEntries)
        {
            entity.UpdatedOn = DateTime.UtcNow;
        }
        
        await base.SaveChangesAsync();
    }
}