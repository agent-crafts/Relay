using Relay.Domain.Entities;
using Xunit;

namespace Relay.Domain.Tests.Entities;

public sealed class DepartmentTests
{
    [Fact]
    public void SoftDelete_preserves_identity_and_prevents_rename()
    {
        var department = Department.Create("Engineering");
        var id = department.Id;
        Assert.True(department.IsActive);
        department.SoftDelete();
        Assert.False(department.IsActive);
        Assert.Equal(id, department.Id);
        Assert.Equal("Engineering", department.Name);
        Assert.NotNull(department.UpdatedAtUtc);
        var updated = department.UpdatedAtUtc;
        department.SoftDelete();
        Assert.Equal(updated, department.UpdatedAtUtc);
        Assert.Throws<InvalidOperationException>(() => department.Rename("Research"));
    }
}
