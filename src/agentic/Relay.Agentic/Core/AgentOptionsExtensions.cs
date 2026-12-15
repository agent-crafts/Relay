namespace Relay.Agentic;

/// <summary>Provides fluent runtime configuration.</summary>
public static class AgentOptionsExtensions
{
    /// <summary>Configures runtime execution settings.</summary>
    public static AgentOptions ConfigureRuntime(this AgentOptions options, Action<AgentOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(configure);
        configure(options);
        return options;
    }

    /// <summary>Sets the cooperative execution deadline.</summary>
    public static AgentOptions UseRunTimeout(this AgentOptions options, TimeSpan timeout) =>
        options.ConfigureRuntime(settings => settings.RunTimeout = timeout);
}
