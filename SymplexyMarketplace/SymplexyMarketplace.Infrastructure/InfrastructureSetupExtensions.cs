using Microsoft.Extensions.DependencyInjection;
using SymplexyMarketplace.Application.ContentSync.Ports;
using SymplexyMarketplace.Application.Platforms.Models;
using SymplexyMarketplace.Application.Ports;
using SymplexyMarketplace.Infrastructure.Adapters;
using SymplexyMarketplace.Infrastructure.ContentSync;
using SymplexyMarketplace.Infrastructure.Options;
using SymplexyMarketplace.Infrastructure.Persistence;
using SymplexyMarketplace.Infrastructure.Repositories;

namespace SymplexyMarketplace.Infrastructure;

public static class InfrastructureSetupExtensions
{
    public static IServiceCollection AddGoogleDriveAdapter(this IServiceCollection services)
    {
        return services.AddScoped<IGoogleDriveAdapter, GoogleDriveAdapter>();
    }

    public static IServiceCollection AddGoogleApisOptions(this IServiceCollection services, string? credentialsPath)
    {
        return services.Configure<GoogleApisOptions>(o => o.CredentialsPath = credentialsPath);
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services, string connectionString)
    {
        return services.AddNpgsql<SymplexyMarketplaceDbContext>(connectionString);
    }

    public static IServiceCollection AddDatabaseRepositories(this IServiceCollection services)
    {
        return services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>))
            .AddScoped<ISearchCategoryRepository, SearchCategoryRepository>()
            .AddScoped<ISearchFunctionRepository, SearchFunctionRepository>();
    }

    public static IServiceCollection AddContentSynchronization(this IServiceCollection services)
    {
        return services.AddScoped<IContentSynchronizer<SearchFunction>, SearchFunctionsSynchronizer>()
            .AddScoped<IContentSynchronizer<SearchCategory>, SearchCategoriesSynchronizer>();
    }
}