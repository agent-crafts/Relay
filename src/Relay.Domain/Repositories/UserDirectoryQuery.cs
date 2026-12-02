namespace Relay.Domain.Repositories;

public enum UserSort { Account, Email, Role, Status }

public sealed record UserDirectoryQuery(string Search, UserSort Sort, bool Descending, int Page, int PageSize);