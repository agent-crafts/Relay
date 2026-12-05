namespace Relay.Agentic.Planning;

/// <summary>Deterministic validation of an agent-generated plan, independent from the model.</summary>
public sealed class PlanValidator
{
    public PlanValidationResult Validate(
        ImplementationPlan? plan,
        IReadOnlySet<string> allowedActions)
    {
        ArgumentNullException.ThrowIfNull(allowedActions);
        var errors = new List<string>();
        if (plan is null)
            return new PlanValidationResult(false, ["A plan is required."]);

        if (string.IsNullOrWhiteSpace(plan.Objective))
            errors.Add("An objective is required.");

        if (plan.Steps is null || plan.Steps.Count == 0)
        {
            errors.Add("At least one step is required.");
            return new PlanValidationResult(false, errors);
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var step in plan.Steps)
        {
            if (step is null)
            {
                errors.Add("A plan step cannot be null.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(step.Id) || !ids.Add(step.Id))
                errors.Add("Step IDs must be nonempty and unique.");
            if (string.IsNullOrWhiteSpace(step.Description))
                errors.Add($"Step '{step.Id}' requires a description.");
            if (string.IsNullOrWhiteSpace(step.Action) || !allowedActions.Contains(step.Action))
                errors.Add($"Action '{step.Action}' is not permitted.");
        }

        return new PlanValidationResult(errors.Count == 0, errors);
    }
}

public sealed record PlanValidationResult(bool IsValid, IReadOnlyList<string> Errors);
