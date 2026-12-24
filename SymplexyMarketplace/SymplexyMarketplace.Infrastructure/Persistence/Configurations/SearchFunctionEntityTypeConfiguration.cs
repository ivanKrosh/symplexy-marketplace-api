using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SymplexyMarketplace.Application.Platforms.Models;

namespace SymplexyMarketplace.Infrastructure.Persistence.Configurations;

public class SearchFunctionEntityTypeConfiguration : IEntityTypeConfiguration<SearchFunction>
{
    public void Configure(EntityTypeBuilder<SearchFunction> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .HasMaxLength(255)
            .IsRequired();
        
        builder.Property(x => x.Code)
            .HasMaxLength(255)
            .IsRequired();
        
        builder.HasIndex(x => x.Code)
            .IsUnique();
    }
}