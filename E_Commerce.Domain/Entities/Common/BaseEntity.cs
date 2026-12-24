namespace E_Commerce.Domain.Entities.Common;

public abstract class BaseEntity<TKey>
{
    public TKey Id { get; set; } = default!;
}
