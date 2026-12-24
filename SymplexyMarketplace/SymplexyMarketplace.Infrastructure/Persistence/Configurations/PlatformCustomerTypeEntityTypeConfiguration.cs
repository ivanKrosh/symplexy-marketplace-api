using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SymplexyMarketplace.Application.Platforms.Models;

namespace SymplexyMarketplace.Infrastructure.Persistence.Configurations;

public class PlatformCustomerTypeEntityTypeConfiguration : IEntityTypeConfiguration<PlatformCustomerType>
{
    public void Configure(EntityTypeBuilder<PlatformCustomerType> builder)
    {
        builder.ToTable("PlatformCustomerTypes");
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .HasMaxLength(255)
            .IsRequired();
        
        builder.Property(x => x.Purpose)
            .HasMaxLength(1000)
            .IsRequired();
    }
}