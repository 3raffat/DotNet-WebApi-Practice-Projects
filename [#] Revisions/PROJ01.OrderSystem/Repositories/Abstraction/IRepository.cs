namespace PROJ01.OrderSystem.Repositories.Abstraction;


public interface IRepository<T>
{
    public Task AddAsync(T request, CancellationToken cancellation = default);
    public Task DeleteAsync(Guid requestId, CancellationToken cancellation = default);
    public Task UpdateAsync(T request, CancellationToken cancellation = default);
    public Task<T?> GetByIdAsync(Guid requestId, CancellationToken cancellation = default);
    public Task<List<T>> GetListAsync(CancellationToken cancellation = default);
    public Task<bool> ExistsByNameAsync(string entityName, CancellationToken cancellation = default);
    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellation = default);

}