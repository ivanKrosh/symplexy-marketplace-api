using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SymplexyMarketplace.Application.Platforms.Models;

namespace SymplexyMarketplace.Infrastructure.Persistence.Configurations;

public class PlatformTradeoffEntityTypeConfiguration : IEntityTypeConfiguration<PlatformTradeoff>
{
    public void Configure(EntityTypeBuilder<PlatformTradeoff> builder)
    {
        builder.ToTable("PlatformTradeoffs");
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .HasMaxLength(255)
            .IsRequired();
        
        builder.Property(x => x.Description)
            .HasMaxLength(1000)
            .IsRequired();
    }
}