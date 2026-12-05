using Relay.Agentic.Planning;

namespace Relay.Agentic.Tests.Planning;

public sealed class PlanValidatorTests
{
    private static readonly IReadOnlySet<string> Allowed = new HashSet<string>(StringComparer.Ordinal)
    {
        "read_repository",
        "generate_plan"
    };

    [Fact]
    public void ValidPlan_IsAccepted()
    {
        var plan = new ImplementationPlan(
            "Review repository",
            [new PlanStep("1", "Inspect relevant source files", "read_repository")]);

        var result = new PlanValidator().Validate(plan, Allowed);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void SchemaValidButUnauthorizedAction_IsRejected()
    {
        var plan = new ImplementationPlan(
            "Deploy application",
            [new PlanStep("1", "Deploy directly to production", "deploy_production")]);

        var result = new PlanValidator().Validate(plan, Allowed);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("not permitted", StringComparison.Ordinal));
    }

    [Fact]
    public void DuplicateStepIds_AreRejected()
    {
        var plan = new ImplementationPlan(
            "Read and plan",
            [
                new PlanStep("1", "Read source", "read_repository"),
                new PlanStep("1", "Create plan", "generate_plan")
            ]);

        Assert.False(new PlanValidator().Validate(plan, Allowed).IsValid);
    }

    [Fact]
    public void MissingSteps_AreRejected()
    {
        var plan = new ImplementationPlan("Nothing to execute", []);

        Assert.False(new PlanValidator().Validate(plan, Allowed).IsValid);
    }
}
