using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SymplexyMarketplace.Application.Platforms.Models;

namespace SymplexyMarketplace.Infrastructure.Persistence.Configurations;

public class PlatformEntityTypeConfiguration : IEntityTypeConfiguration<Platform>
{
    public void Configure(EntityTypeBuilder<Platform> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .HasMaxLength(255)
            .IsRequired();
        
        builder.Property(x => x.Description)
            .HasMaxLength(1000)
            .IsRequired();
        
        builder.Property(x => x.Link)
            .HasMaxLength(1000)
            .IsRequired();
        
        builder.Property(x => x.Summary)
            .HasMaxLength(2000)
            .IsRequired();

        builder.HasMany(x => x.SearchCategories)
            .WithMany();
        
        builder.HasMany(x => x.SearchFunctions)
            .WithMany();
        
        builder.HasMany(b => b.Functions)
            .WithOne()
            .HasForeignKey(f => f.PlatformId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(b => b.Tradeoffs)
            .WithOne()
            .HasForeignKey(f => f.PlatformId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(b => b.CustomerTypes)
            .WithOne()
            .HasForeignKey(f => f.PlatformId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(b => b.Tariffs)
            .WithOne()
            .HasForeignKey(f => f.PlatformId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(p => p.Alternatives)
            .WithMany()
            .UsingEntity<PlatformAlternative>(
                "PlatformAlternatives",
                j => j
                    .HasOne<Platform>()
                    .WithMany()
                    .HasForeignKey(p => p.AlternativeId)
                    .OnDelete(DeleteBehavior.NoAction),
                j => j
                    .HasOne<Platform>()
                    .WithMany()
                    .HasForeignKey(x => x.PlatformId)
                    .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("PlatformId", "AlternativeId");
                });
    }
}