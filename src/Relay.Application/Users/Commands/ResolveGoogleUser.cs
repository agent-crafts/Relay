using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Users.Commands;

/// <summary>Construct from verified Google claims, never from client-submitted identity fields.</summary>
public sealed record ResolveGoogleUserCommand(string GoogleSubject, string Email, string? DisplayName = null, string? PictureUrl = null);

public abstract record ResolveGoogleUserResult
{
    private ResolveGoogleUserResult() { }

    public sealed record Resolved(Guid UserId, string Email, string DisplayName, UserRole Role, bool WasCreated)
        : ResolveGoogleUserResult;

    public sealed record Inactive : ResolveGoogleUserResult;
}

public sealed class ResolveGoogleUserHandler(IUserRepository users, IUnitOfWork work)
{
    public async Task<ResolveGoogleUserResult> HandleAsync(ResolveGoogleUserCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentException.ThrowIfNullOrWhiteSpace(command.GoogleSubject);
        cancellationToken.ThrowIfCancellationRequested();

        var user = await users.GetByGoogleSubjectAsync(command.GoogleSubject, cancellationToken);
        var isNew = user is null;
        if (user is null)
        {
            user = User.CreateMember(command.GoogleSubject, command.Email, command.DisplayName);
            user.SyncGoogleProfile(command.GoogleSubject, command.Email, command.DisplayName, command.PictureUrl);
            users.Add(user);
            await work.SaveChangesAsync(cancellationToken);
        }
        else
        {
            if (!user.IsActive) return new ResolveGoogleUserResult.Inactive();
            var previousEmail = user.Email;
            var previousName = user.DisplayName;
            var previousPicture = user.PictureUrl;
            user.SyncGoogleProfile(command.GoogleSubject, command.Email, command.DisplayName, command.PictureUrl);
            if (previousEmail != user.Email || previousName != user.DisplayName || previousPicture != user.PictureUrl)
                await work.SaveChangesAsync(cancellationToken);
        }

        return new ResolveGoogleUserResult.Resolved(user.Id, user.Email, user.DisplayName, user.Role, isNew);
    }
}