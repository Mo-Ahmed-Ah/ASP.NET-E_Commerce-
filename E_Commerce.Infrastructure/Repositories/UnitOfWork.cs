using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Infrastructure.Data.Contexts;

namespace E_Commerce.Infrastructure.Repositories;

internal class UnitOfWork : IUnitOfWork
{
    private readonly Dictionary<string, object> _repositories = [];
    private readonly ECommerceDbContext _dbContext;

    public UnitOfWork(ECommerceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>, new()
    {
        var type = typeof(TEntity).Name;
        if (_repositories.TryGetValue(type, out var repository))
        {
            return (IGenericRepository<TEntity, Tkey>)repository;
        }
        var _repository = new GenericRepository<TEntity, Tkey>(_dbContext);
        _repositories[type] = _repository;
        return _repository;
    }

    public Task<int> SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
