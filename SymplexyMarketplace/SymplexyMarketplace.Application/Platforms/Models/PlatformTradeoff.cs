namespace SymplexyMarketplace.Application.Platforms.Models;

public class PlatformTradeoff
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string Description { get; set; }
    
    public bool IsBenefit { get;set; }
    
    public int PlatformId { get; set; }
}