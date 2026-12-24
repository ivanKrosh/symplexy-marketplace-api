using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SymplexyMarketplace.Application.Platforms.Models;

namespace SymplexyMarketplace.Infrastructure.Persistence.Configurations;

public class SearchCategoryEntityTypeConfiguration : IEntityTypeConfiguration<SearchCategory>
{
    public void Configure(EntityTypeBuilder<SearchCategory> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.Code)
            .HasConversion<string>()
            .HasMaxLength(255)
            .IsRequired();
        
        builder.HasIndex(x => x.Code)
            .IsUnique();
    }
}