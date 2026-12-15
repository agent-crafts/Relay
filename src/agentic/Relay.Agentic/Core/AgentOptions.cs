using Microsoft.Extensions.DependencyInjection;

namespace Relay.Agentic;

/// <summary>Configures agent execution timeout and lifecycle logging.</summary>
public sealed class AgentOptions
{
    /// <summary>Gets the service collection for feature registration extensions.</summary>
    public IServiceCollection Services { get; }

    /// <summary>Creates SDK configuration for the supplied service collection.</summary>
    public AgentOptions(IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        Services = services;
    }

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

    /// <summary>Configures runtime execution settings.</summary>
    public AgentOptions ConfigureRuntime(Action<AgentOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        configure(this);
        return this;
    }

    /// <summary>Sets the cooperative execution deadline.</summary>
    public AgentOptions UseRunTimeout(TimeSpan timeout)
    {
        RunTimeout = timeout;
        return this;
    }
}
