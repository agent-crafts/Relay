namespace Relay.Application.Security;

public interface ISecretProtector
{
    string Protect(string secret, string purpose);
    string Unprotect(string protectedSecret, string purpose);
}
