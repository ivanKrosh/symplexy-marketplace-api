using Microsoft.Extensions.Options;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using SymplexyMarketplace.Application.ContentSync.Ports;
using SymplexyMarketplace.Infrastructure.Options;

namespace SymplexyMarketplace.Infrastructure.Adapters;

public class GoogleDriveAdapter : IGoogleDriveAdapter
{
    private readonly GoogleCredential _credentials;
    
    public GoogleDriveAdapter(IOptions<GoogleApisOptions> googleApisOptions)
    {
        using var credStream = File.OpenRead(googleApisOptions.Value.CredentialsPath ?? string.Empty);
        var serviceAccountCredentials = ServiceAccountCredential.FromServiceAccountData(credStream);
        
        _credentials = GoogleCredential
            .FromServiceAccountCredential(serviceAccountCredentials)
            .CreateScoped(new []
            {
                SheetsService.Scope.SpreadsheetsReadonly,
                DriveService.Scope.DriveReadonly
            });
    }
    
    public async Task<IList<IList<object>>> GetSpreadsheetContent(string spreadsheetId, string range)
    {
        var sheetService = new SheetsService(new BaseClientService.Initializer
        {
            HttpClientInitializer = _credentials
        });

        var request = sheetService.Spreadsheets.Values.Get(spreadsheetId, range);
        var response = await request.ExecuteAsync();

        return response?.Values ?? new List<IList<object>>();
    }

    public async Task DownloadFile(string fileId)
    {
        throw new NotImplementedException();
    }
}