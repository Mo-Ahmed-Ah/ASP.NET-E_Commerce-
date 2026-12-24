using E_Commerce.Domain.Entities.Common;
using System.Linq.Expressions;

namespace E_Commerce.Domain.Contracts;

public interface ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>, new()
{
    ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; }
    Expression<Func<TEntity, bool>> Criteria { get; }
    Expression<Func<TEntity, object>> OrderBy { get; }
    Expression<Func<TEntity, object>> OrderByDescending { get; }
    int Take { get; }
    int Skip { get;}
    bool IsPaginated { get; }
}
 