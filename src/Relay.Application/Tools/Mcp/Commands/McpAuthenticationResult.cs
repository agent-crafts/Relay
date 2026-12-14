namespace Relay.Application.Tools.Mcp.Commands;

public enum McpAuthenticationResult
{
    Success,
    ServerNotFound,
    InvalidSettings,
    ConnectionFailed,
    PersistenceConflict
}
