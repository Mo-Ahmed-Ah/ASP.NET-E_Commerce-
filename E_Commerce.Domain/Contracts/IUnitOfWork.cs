using E_Commerce.Domain.Entities.Common;

namespace E_Commerce.Domain.Contracts;

public interface IUnitOfWork
{
    IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>, new();
    Task<int> SaveChangesAsync();
}
