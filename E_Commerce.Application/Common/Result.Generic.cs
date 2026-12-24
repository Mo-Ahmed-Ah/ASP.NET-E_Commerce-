namespace E_Commerce.Application.Common;

public class Result<TEntity> : Result
{
    private readonly TEntity Entity;
    public TEntity data => IsSuccess ? Entity : throw new InvalidOperationException("Cannot Access Data With Failed Operation");
    public Result(TEntity entity) : base(true, Array.Empty<Error>())
    {
        Entity = entity;
    }

    public Result(Error error) : base(false, new[] { error })
    {
        Entity = default!;
    }
    public Result(IReadOnlyList<Error> errors) : base(false, errors)
    {
        Entity = default!;
    }
    public static Result<TEntity> Ok(TEntity entity) => new(entity);
    public static Result<TEntity> Fail(Error error) => new(error);
    public static Result<TEntity> Fail(IReadOnlyList<Error> errors) => new(errors);
}
