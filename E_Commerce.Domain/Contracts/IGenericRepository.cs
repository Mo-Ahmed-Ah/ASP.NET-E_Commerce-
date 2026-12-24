using E_Commerce.Domain.Entities.Common;

namespace E_Commerce.Domain.Contracts;

public interface IGenericRepository<TEntity, Tkey> where TEntity : BaseEntity<Tkey>, new()
{
    Task AddAsync(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<TEntity?> GetByIdAsync(Tkey id);
    Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, Tkey> spec);
    Task<IReadOnlyList<TEntity>> GetAllAsync();
    Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, Tkey> spec);
    Task<int> CountAsync(ISpecifications<TEntity, Tkey> spec);
}
