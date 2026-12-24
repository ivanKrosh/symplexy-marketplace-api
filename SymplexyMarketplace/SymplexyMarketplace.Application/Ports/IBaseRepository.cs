namespace SymplexyMarketplace.Application.Ports;

public interface IBaseRepository<T>
{
    Task<List<T>> GetAllAsync();

    Task AddAsync(T entity);

    Task AddRangeAsync(IEnumerable<T> entities);
    
    Task UpdateRangeAsync(IEnumerable<T> entities);
}