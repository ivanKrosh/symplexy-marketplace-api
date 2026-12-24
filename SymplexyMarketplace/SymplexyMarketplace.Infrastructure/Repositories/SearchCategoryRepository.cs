using SymplexyMarketplace.Application.Platforms.Models;
using SymplexyMarketplace.Application.Ports;
using SymplexyMarketplace.Infrastructure.Persistence;

namespace SymplexyMarketplace.Infrastructure.Repositories;

public class SearchCategoryRepository(SymplexyMarketplaceDbContext context) :
    BaseRepository<SearchCategory>(context), ISearchCategoryRepository
{ }