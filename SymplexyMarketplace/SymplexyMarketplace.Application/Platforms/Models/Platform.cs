using SymplexyMarketplace.Application.Models;

namespace SymplexyMarketplace.Application.Platforms.Models;

public class Platform : AuditableModel
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string Description { get; set; }
    
    public required string Link { get; set; }
    
    public required string Summary { get; set; }
    
    public double Rating { get; set; }
    
    public ICollection<SearchCategory> SearchCategories { get; set; }
    
    public ICollection<SearchFunction> SearchFunctions { get; set; }
    
    public ICollection<PlatformFunction> Functions { get; set; }
    
    public ICollection<PlatformTradeoff> Tradeoffs { get; set; }
    
    public ICollection<PlatformCustomerType> CustomerTypes { get; set; }
    
    public ICollection<PlatformTariff> Tariffs { get; set; }
    
    public ICollection<Platform> Alternatives { get; set; }
}