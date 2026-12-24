namespace SymplexyMarketplace.Application.Ports;

public interface IContentSynchronizer<T> where T : class
{
    Task Sync();
}