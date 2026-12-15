using Relay.Agentic.Abstractions.Mcp.Authentication;
using System.Linq.Expressions;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Application.Tools.Mcp.Commands;
using Relay.Application.Tools.Mcp.Queries;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;
using Relay.Domain.Services;

namespace Relay.Application.Tests.Tools.Mcp;

public sealed class McpAuthenticationCommandTests
{
    [Theory]
    [InlineData(false, McpAuthenticationResult.Success, 1)]
    [InlineData(true, McpAuthenticationResult.ConnectionFailed, 0)]
    public async Task Saving_a_credential_validates_the_connection_before_starting_the_transaction(
        bool connectionFails, McpAuthenticationResult expected, int expectedSaves)
    {
        var server = McpServer.Create("Test server", "https://example.org/mcp");
        var store = new TestStore(server);
        var discovery = new DiscoverMcpToolsHandler(new TestDiscovery(store, connectionFails));
        var command = new SaveMcpBearerTokenHandler(store, new TestProtector(), store, discovery);

        var result = await command.Handle(new SaveMcpBearerTokenCommand(server.Id, "test-token", null), CancellationToken.None);

        Assert.Equal(expected, result);
        Assert.Equal(expectedSaves, store.Transactions);
        Assert.Equal(expectedSaves, store.Saves);
        Assert.Equal(connectionFails ? McpAuthenticationType.None : McpAuthenticationType.BearerToken, server.AuthenticationType);
        Assert.Equal(connectionFails ? null : TestProtector.ProtectedCredential, server.ProtectedCredential);
    }

    [Fact]
    public async Task Removing_a_credential_from_an_anonymous_server_does_not_save()
    {
        var server = McpServer.Create("Test server", "https://example.org/mcp");
        var store = new TestStore(server);
        var command = new RemoveMcpCredentialHandler(store, store);

        var result = await command.Handle(new RemoveMcpCredentialCommand(server.Id), CancellationToken.None);

        Assert.Equal(McpAuthenticationResult.InvalidSettings, result);
        Assert.Equal(1, store.Transactions);
        Assert.Equal(0, store.Saves);
    }

    private sealed class TestDiscovery(TestStore store, bool connectionFails) : IMcpToolDiscovery
    {
        public Task<IReadOnlyList<McpToolDescriptor>> DiscoverAsync(Uri endpoint, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<McpToolDescriptor>> DiscoverAuthenticatedAsync(
            McpConnectionDefinition connection,
            IMcpCredentialProvider credentialProvider,
            CancellationToken cancellationToken = default)
        {
            Assert.False(store.InTransaction);

            if (connectionFails)
                throw new HttpRequestException("Test connection failure.");

            return Task.FromResult<IReadOnlyList<McpToolDescriptor>>([]);
        }
    }

    private sealed class TestProtector : ISecretProtector
    {
        public const string ProtectedCredential = "protected-test-token";

        public string Protect(string secret, string purpose) => ProtectedCredential;

        public string Unprotect(string protectedSecret, string purpose) => throw new NotSupportedException();
    }

    private sealed class TestStore(McpServer server) : IMcpServerRepository, IUnitOfWork
    {
        public bool InTransaction { get; private set; }
        public int Transactions { get; private set; }
        public int Saves { get; private set; }

        public async Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            Func<TResult, bool> succeeded,
            Func<PersistenceFailure, TResult> onFailure,
            CancellationToken token = default)
        {
            Transactions++;
            InTransaction = true;

            try
            {
                var savesBefore = Saves;
                var result = await operation(token);
                Assert.Equal(succeeded(result) ? 1 : 0, Saves - savesBefore);
                return result;
            }
            finally
            {
                InTransaction = false;
            }
        }

        public Task<int> SaveChangesAsync(CancellationToken token = default)
        {
            Assert.True(InTransaction);
            return Task.FromResult(++Saves);
        }

        public Task<string?> GetEndpointAsync(Guid id, CancellationToken token)
        {
            Assert.False(InTransaction);
            return Task.FromResult(id == server.Id ? server.Endpoint : null);
        }

        public Task<McpServerCredential?> GetCredentialAsync(Guid id, CancellationToken token) =>
            throw new NotSupportedException();

        public Task<McpServer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            Assert.True(InTransaction);
            return Task.FromResult(id == server.Id ? server : null);
        }

        public Task<McpServer?> SingleOrDefaultAsync(
            Expression<Func<McpServer, bool>> predicate, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<McpServer>> ListAsync(
            int skip = 0, int take = 50, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<McpServer>> ListByStatusAsync(bool? enabled, CancellationToken token) =>
            throw new NotSupportedException();

        public void Add(McpServer entity) => throw new NotSupportedException();
        public void Update(McpServer entity) => throw new NotSupportedException();
        public void Remove(McpServer entity) => throw new NotSupportedException();
    }
}
