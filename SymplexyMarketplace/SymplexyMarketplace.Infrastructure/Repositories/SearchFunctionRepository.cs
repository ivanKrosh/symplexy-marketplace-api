using SymplexyMarketplace.Application.ContentSync.Ports;
using SymplexyMarketplace.Application.Platforms.Models;
using SymplexyMarketplace.Application.Ports;
using SymplexyMarketplace.Infrastructure.Persistence;

namespace SymplexyMarketplace.Infrastructure.Repositories;

public class SearchFunctionRepository(SymplexyMarketplaceDbContext context) : 
    BaseRepository<SearchFunction>(context), ISearchFunctionRepository {}