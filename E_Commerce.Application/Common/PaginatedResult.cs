namespace E_Commerce.Application.Common;

public class PaginatedResult<TEntity>
{
    public PaginatedResult(int pageIndex, int pageSize, int count, IReadOnlyList<TEntity> date)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        Count = count;
        Date = date;
        PageCount = int.Parse(Decimal.Round((Decimal)Count / (Decimal)PageSize).ToString());
    }
    public int PageIndex { get; }
    public int PageSize { get; }
    public int Count { get; }
    public int PageCount { get; }
    public IReadOnlyList<TEntity> Date { get; }
}
