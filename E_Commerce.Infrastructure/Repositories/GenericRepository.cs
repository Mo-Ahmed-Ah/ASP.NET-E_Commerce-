using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Infrastructure.Data.Contexts;
using E_Commerce.Infrastructure.Spacifications;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

internal class GenericRepository<TEntity, Tkey> : IGenericRepository<TEntity, Tkey> where TEntity : BaseEntity<Tkey>, new()
{
    private readonly ECommerceDbContext _dbContext;

    public GenericRepository(ECommerceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(TEntity entity)
    {
        await _dbContext.Set<TEntity>().AddAsync(entity);
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync()
    {
        return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(Tkey id)
    {
        return await _dbContext.Set<TEntity>().FindAsync(id);
    }

    public void Remove(TEntity entity)
    {
        _dbContext.Set<TEntity>().Remove(entity);
    }

    public void Update(TEntity entity)
    {
        _dbContext.Set<TEntity>().Update(entity);
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, Tkey> spec)
    {
        var query = SpacificationEvaluator.GenerateQuery<TEntity, Tkey>(_dbContext.Set<TEntity>(), spec);
        return await query.ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, Tkey> spec)
    {
        var query = SpacificationEvaluator.GenerateQuery<TEntity, Tkey>(_dbContext.Set<TEntity>(), spec);
        return await query.FirstOrDefaultAsync();
    }

    public async Task<int> CountAsync(ISpecifications<TEntity, Tkey> spec)
    {
        var query = SpacificationEvaluator.GenerateQuery<TEntity, Tkey>(_dbContext.Set<TEntity>(), spec);
        return await query.CountAsync();
    }
}
