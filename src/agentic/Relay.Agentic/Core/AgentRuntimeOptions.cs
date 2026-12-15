namespace Relay.Agentic;

/// <summary>Configures agent execution timeout and lifecycle logging.</summary>
public sealed class AgentRuntimeOptions
{
    private TimeSpan _runTimeout = TimeSpan.FromMinutes(2);

    /// <summary>Gets or sets the cooperative execution deadline.</summary>
    public TimeSpan RunTimeout
    {
        get => _runTimeout;
        set
        {
            if (value <= TimeSpan.Zero || value.TotalMilliseconds > uint.MaxValue - 1)
                throw new ArgumentOutOfRangeException(nameof(value));

            _runTimeout = value;
        }
    }

    /// <summary>Enables agent runner lifecycle logging. Disabled by default.</summary>
    public bool EnableLogging { get; set; }
}
