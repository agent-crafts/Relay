using Relay.Agentic.Runtime;

namespace Relay.Agentic.Tests.Runtime;

public sealed class AgentRuntimeTests
{
    [Fact]
    public void Constructor_RejectsMissingModelClient()
    {
        Assert.Throws<ArgumentNullException>(() => new AgentRuntime(null!));
    }
}
