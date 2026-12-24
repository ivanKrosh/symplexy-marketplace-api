using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using SymplexyMarketplace.Application.ContentSync.Ports;
using SymplexyMarketplace.Application.Options;
using SymplexyMarketplace.Application.Platforms.Models;
using SymplexyMarketplace.Application.Ports;

namespace SymplexyMarketplace.Infrastructure.ContentSync;

public class SearchCategoriesSynchronizer(
    IOptions<ApplicationOptions> options,
    IGoogleDriveAdapter googleDriveAdapter, 
    ISearchCategoryRepository categoryRepository,
    ILogger<SearchCategoriesSynchronizer> logger) : IContentSynchronizer<SearchCategory>
{
    public async Task Sync()
    {
        var sourceSheetId = options.Value.SourceSheetId;
        if (string.IsNullOrEmpty(sourceSheetId))
        {
            logger.LogError("Synchronization process is aborted. Source sheet id is empty.");
            return;
        }
        
        logger.LogInformation("Starting to sync categories.");
        
        var toAdd = new List<SearchCategory>();
        var toUpdate = new List<SearchCategory>();
        
        var sourceCategories = await googleDriveAdapter.GetSpreadsheetContent(sourceSheetId, "tokens!A2:C");
        
        var dbCategpries = await categoryRepository.GetAllAsync();
        var categoriesMap = dbCategpries
            .ToDictionary(c => c.Code, c => c);
        
        logger.LogInformation($"Selected {sourceCategories.Count()} categories.");
        
        foreach (var categoryData in sourceCategories)
        {
            var columnsCount = categoryData.Count;
            if (columnsCount == 0)
            {
                continue;
            }
            
            var isChild = columnsCount == 3;
            
            var code = categoryData[1].ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(code))
            {
                continue;
            }
            
            if (categoriesMap.TryGetValue(code, out var category))
            {
                var name = categoryData[0].ToString() ?? string.Empty;
                if (!isChild)
                {
                    if (category.Name != name)
                    {
                        category.Name = name;
                        toUpdate.Add(category);
                    }
                }
                else
                {
                    var parentCode = categoryData[2].ToString() ?? string.Empty;
                    if (category.Name != name || category.ParentCode !=parentCode)
                    {
                        category.Name = name;
                        category.ParentCode = parentCode;
                        
                        toUpdate.Add(category);
                    }
                }
            }
            else
            {
                var newCategory = new SearchCategory
                {
                    Name = categoryData[0].ToString() ?? string.Empty,
                    Code = categoryData[1].ToString() ?? string.Empty,
                };

                if (isChild)
                {
                    newCategory.ParentCode = categoryData[2].ToString() ?? string.Empty;
                }
                
                toAdd.Add(newCategory);
            }
        }

        if (toAdd.Count > 0)
        {
            await categoryRepository.AddRangeAsync(toAdd);
            logger.LogInformation($"Added the following categories: {string.Join(',', toAdd.Select(c => c.Code))}");
        }
        
        if (toUpdate.Count > 0)
        {
            await categoryRepository.UpdateRangeAsync(toUpdate);
            logger.LogInformation($"Updated the following categories: {string.Join(',', toUpdate.Select(c => c.Code))}");
        }
        
        logger.LogInformation("The categories have been synced.");
    }
}