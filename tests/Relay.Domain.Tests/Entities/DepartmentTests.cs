using Relay.Domain.Entities;
using Xunit;

namespace Relay.Domain.Tests.Entities;

public sealed class DepartmentTests
{
    [Fact]
    public void Description_is_optional_trimmed_and_can_be_cleared()
    {
        var department = Department.Create("Engineering", "  Build software  ");
        Assert.Equal("Build software", department.Description);
        department.Update("Technology", " ");
        Assert.Equal("Technology", department.Name);
        Assert.Null(department.Description);
        Assert.NotNull(department.UpdatedAtUtc);
        Assert.Null(Department.Create("Engineering").Description);
    }

    [Fact]
    public void Invalid_description_does_not_mutate_department()
    {
        var department = Department.Create("Engineering", new string('a', Department.DescriptionLimit));
        Assert.Throws<ArgumentException>(() => department.Update("Technology", new string('a', Department.DescriptionLimit + 1)));
        Assert.Throws<ArgumentException>(() => Department.Create("Engineering", "bad\0text"));
        Assert.Equal("Engineering", department.Name);
        Assert.Equal(Department.DescriptionLimit, department.Description!.Length);
        department.SoftDelete();
        Assert.Throws<InvalidOperationException>(() => department.Update("Technology", null));
    }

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
