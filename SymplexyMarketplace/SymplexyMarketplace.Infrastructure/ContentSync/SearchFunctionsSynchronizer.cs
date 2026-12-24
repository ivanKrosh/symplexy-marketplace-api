using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using SymplexyMarketplace.Application.ContentSync.Ports;
using SymplexyMarketplace.Application.Options;
using SymplexyMarketplace.Application.Platforms.Models;
using SymplexyMarketplace.Application.Ports;

namespace SymplexyMarketplace.Infrastructure.ContentSync;

public class SearchFunctionsSynchronizer(
    IOptions<ApplicationOptions> options,
    IGoogleDriveAdapter googleDriveAdapter, 
    ISearchFunctionRepository functionRepository,
    ILogger<SearchCategoriesSynchronizer> logger) : IContentSynchronizer<SearchFunction>
{
    public async Task Sync()
    {
        var sourceSheetId = options.Value.SourceSheetId;
        if (string.IsNullOrEmpty(sourceSheetId))
        {
            logger.LogError("Synchronization process is aborted. Source sheet id is empty.");
            return;
        }
        
        logger.LogInformation("Starting to sync functions.");
        
        var toAdd = new List<SearchFunction>();
        var toUpdate = new List<SearchFunction>();
        
        var sourceFunctions = await googleDriveAdapter.GetSpreadsheetContent(sourceSheetId, "tokens!E2:F");
        
        var dbFunctions = await functionRepository.GetAllAsync();
        var functionsMap = dbFunctions
            .ToDictionary(c => c.Code, c => c);
        
        logger.LogInformation($"Selected {sourceFunctions.Count()} functions.");
        
        foreach (var functionData in sourceFunctions)
        {
            if (functionData.Count == 0)
            {
                continue;
            }
            
            var code = functionData[1].ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(code))
            {
                continue;
            }
            
            if (functionsMap.TryGetValue(code, out var function))
            {
                var name = functionData[0].ToString() ?? string.Empty;
                if (function.Name != name)
                {
                    function.Name = name;
                    toUpdate.Add(function);
                }
            }
            else
            {
                toAdd.Add(new SearchFunction
                {
                    Name = functionData[0].ToString() ?? string.Empty,
                    Code = functionData[1].ToString() ?? string.Empty,
                });
            }
        }

        if (toAdd.Count > 0)
        {
            await functionRepository.AddRangeAsync(toAdd);
            logger.LogInformation($"Added the following functions: {string.Join(',', toAdd.Select(c => c.Code))}");
        }
        
        if (toUpdate.Count > 0)
        {
            await functionRepository.UpdateRangeAsync(toUpdate);
            logger.LogInformation($"Updated the following functions: {string.Join(',', toUpdate.Select(c => c.Code))}");
        }
        
        logger.LogInformation("The functions have been synced.");
    }
}