namespace SymplexyMarketplace.Application.Platforms.Models;

public class PlatformTariff
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string Price { get; set; }
    
    public required string Description { get; set; }
    
    public int PlatformId { get; set; }
}