using SymplexyMarketplace.Application.Models;

namespace SymplexyMarketplace.Application.Platforms.Models;

public class SearchCategory : AuditableModel
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string Code { get; set; }
    
    public string? ParentCode { get; set; }
}