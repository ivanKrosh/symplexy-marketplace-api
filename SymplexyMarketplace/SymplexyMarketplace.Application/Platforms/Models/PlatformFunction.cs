namespace SymplexyMarketplace.Application.Platforms.Models;

public class PlatformFunction
{
    public int Id  { get; set; }
    
    public required string Name { get; set; }
    
    public required string Description { get; set; }
    
    public int PlatformId { get; set; }
}