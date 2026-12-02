using System.Net.Mail;
using Relay.Domain.Enums;

namespace Relay.Domain.Entities;

public sealed class User : Base
{
    private User(string googleSubject, string email, string? displayName, UserRole role)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(googleSubject);
        if (googleSubject.Any(char.IsWhiteSpace))
            throw new ArgumentException("A Google subject cannot contain whitespace.", nameof(googleSubject));

        GoogleSubject = googleSubject;
        Email = ValidateEmail(email);
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? Email : displayName.Trim();
        Role = role;
    }

    // Opaque subject from a validated Google identity, not an email or a login token.
    public string GoogleSubject { get; }
    public string Email { get; private set; }
    public string DisplayName { get; private set; }
    public string? PictureUrl { get; private set; }
    public UserRole Role { get; }
    public bool IsActive { get; private set; } = true;

    public static User CreateMember(string googleSubject, string email, string? displayName = null) =>
        new(googleSubject, email, displayName, UserRole.Member);

    // For explicit workspace provisioning, never automatic first-login registration.
    public static User CreateOwner(string googleSubject, string email, string? displayName = null) =>
        new(googleSubject, email, displayName, UserRole.Owner);

    public void SyncGoogleProfile(string googleSubject, string email, string? displayName, string? pictureUrl = null)
    {
        if (!IsActive || !string.Equals(GoogleSubject, googleSubject, StringComparison.Ordinal))
            throw new InvalidOperationException("Cannot update this user from the supplied Google identity.");

        var address = ValidateEmail(email);
        var name = string.IsNullOrWhiteSpace(displayName) ? address : displayName.Trim();
        if (Email == address && DisplayName == name && PictureUrl == pictureUrl) return;

        Email = address;
        DisplayName = name;
        PictureUrl = pictureUrl;
        MarkUpdated();
    }

    public void Deactivate()
    {
        if (Role == UserRole.Owner) throw new InvalidOperationException("The workspace owner cannot be deactivated.");
        if (!IsActive) return;
        IsActive = false;
        MarkUpdated();
    }

    private static string ValidateEmail(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        var address = email.Trim();
        if (!MailAddress.TryCreate(address, out var parsed) || parsed.Address != address || address.Any(char.IsControl))
            throw new ArgumentException("Expected an email address, not a display name or address list.", nameof(email));
        return address;
    }
}