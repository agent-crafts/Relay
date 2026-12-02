namespace Relay.Domain.Queries;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, PageInfo Pagination)
{
    public PagedResult<TResult> Select<TResult>(Func<T, TResult> selector) =>
        new(Items.Select(selector).ToArray(), Pagination);
}

public sealed class PageInfo
{
    public PageInfo(int requestedPage, int pageSize, int total)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(requestedPage);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
        ArgumentOutOfRangeException.ThrowIfNegative(total);
        PageSize = pageSize;
        Total = total;
        Page = Math.Min(requestedPage, LastPage);
    }

    public int Page { get; }
    public int PageSize { get; }
    public int Total { get; }
    public int LastPage => Total == 0 ? 1 : (Total - 1) / PageSize + 1;
    public int Offset => (Page - 1) * PageSize;
    public int FirstRow => Total == 0 ? 0 : Offset + 1;
    public int LastRow => Offset + Math.Min(PageSize, Total - Offset);
}