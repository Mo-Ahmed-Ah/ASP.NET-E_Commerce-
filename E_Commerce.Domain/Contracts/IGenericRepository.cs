using E_Commerce.Domain.Entities.Common;

namespace E_Commerce.Domain.Contracts;

public interface IGenericRepository<TEntity, Tkey> where TEntity : BaseEntity<Tkey>, new()
{
    Task AddAsyn(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<TEntity?> GetByIdAsync(Tkey id);
    Task<IReadOnlyList<TEntity>> GetAllAsync();
}
