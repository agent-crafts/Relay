using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Xunit;

namespace Relay.Domain.Tests.Entities;

public sealed class TeamMemberTests
{
    private static TeamMember Create() => TeamMember.Create("Developer", "code", "Engineer", Guid.NewGuid(), Guid.NewGuid(), additionalInstructions: "Focus on backend.");

    [Fact]
    public void Create_PreservesMemberInstructions()
    {
        var member = Create();
        Assert.Equal("Focus on backend.", member.AdditionalInstructions);
        Assert.Equal(TeamMemberStatus.Active, member.Status);
        Assert.Null(member.ReportsToId);
    }

    [Fact]
    public void ReportingLine_RejectsSelfAndIndirectCycles()
    {
        var member = Create();
        var manager = Create();
        Assert.Throws<InvalidOperationException>(() => member.SetReportingLine(member.Id, new Dictionary<Guid, Guid?>()));
        Assert.Throws<InvalidOperationException>(() => member.SetReportingLine(manager.Id, new Dictionary<Guid, Guid?> { [manager.Id] = member.Id }));
        Assert.Null(member.ReportsToId);
    }

    [Fact]
    public void ReportingLine_AcceptsExistingManagerAndRoot()
    {
        var member = Create();
        var manager = Create();
        member.SetReportingLine(manager.Id, new Dictionary<Guid, Guid?> { [manager.Id] = null });
        Assert.Equal(manager.Id, member.ReportsToId);
        member.SetReportingLine(null, new Dictionary<Guid, Guid?>());
        Assert.Null(member.ReportsToId);
    }
}
