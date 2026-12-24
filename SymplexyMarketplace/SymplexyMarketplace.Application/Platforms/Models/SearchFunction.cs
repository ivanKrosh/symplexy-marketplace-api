using SymplexyMarketplace.Application.Models;

namespace SymplexyMarketplace.Application.Platforms.Models;

public class SearchFunction : AuditableModel
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string Code { get; set; }
}