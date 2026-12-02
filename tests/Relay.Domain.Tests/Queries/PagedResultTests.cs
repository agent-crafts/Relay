using Relay.Domain.Queries;

namespace Relay.Domain.Tests.Queries;

public class PagedResultTests
{
    [Theory]
    [InlineData(1, 0, 1, 1, 0, 0)]
    [InlineData(1, 10, 1, 1, 1, 10)]
    [InlineData(2, 21, 2, 3, 11, 20)]
    [InlineData(int.MaxValue, 21, 3, 3, 21, 21)]
    [InlineData(int.MaxValue, int.MaxValue, 214748365, 214748365, 2147483641, int.MaxValue)]
    public void Page_info_calculates_ranges_and_clamps_out_of_range_pages(int requested, int total, int page, int lastPage, int firstRow, int lastRow)
    {
        var info = new PageInfo(requested, 10, total);
        Assert.Equal((page, lastPage, firstRow, lastRow), (info.Page, info.LastPage, info.FirstRow, info.LastRow));
    }

    [Fact]
    public void Projection_keeps_the_same_paging_metadata()
    {
        var source = new PagedResult<int>([21], new PageInfo(3, 10, 21));
        var result = source.Select(number => number.ToString());
        Assert.Equal("21", Assert.Single(result.Items));
        Assert.Same(source.Pagination, result.Pagination);
    }
}