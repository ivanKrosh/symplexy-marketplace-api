namespace SymplexyMarketplace.Application.Platforms.Models;

public class PlatformCustomerType
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string Purpose { get; set; }
    
    public int PlatformId { get; set; }
}