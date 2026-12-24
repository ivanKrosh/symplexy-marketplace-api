namespace SymplexyMarketplace.Application.ContentSync.Ports;

public interface IGoogleDriveAdapter
{
    Task<IList<IList<object>>> GetSpreadsheetContent(string spreadsheetId, string range);
    
    Task DownloadFile(string fileId);
}