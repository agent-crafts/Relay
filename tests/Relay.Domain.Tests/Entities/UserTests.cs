using Relay.Domain.Entities;
using Relay.Domain.Enums;

namespace Relay.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void New_member_has_a_local_identity_and_an_active_non_owner_role()
    {
        var user = User.CreateMember("google-123", " engineer@gmail.com ");

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal(TimeSpan.Zero, user.CreatedAtUtc.Offset);
        Assert.Null(user.UpdatedAtUtc);
        Assert.Equal(UserRole.Member, user.Role);
        Assert.True(user.IsActive);
        Assert.Equal("engineer@gmail.com", user.DisplayName);
    }

    [Theory]
    [InlineData("", "user@gmail.com")]
    [InlineData("subject ", "user@gmail.com")]
    [InlineData("subject", "not-an-email")]
    [InlineData("subject", "Somebody <user@gmail.com>")]
    public void Rejects_invalid_identity_data(string subject, string email) =>
        Assert.ThrowsAny<ArgumentException>(() => User.CreateMember(subject, email));

    [Fact]
    public void Profile_changes_keep_the_same_identity_and_role()
    {
        var user = User.CreateMember("abc", "before@gmail.com");
        var id = user.Id;
        user.SyncGoogleProfile("abc", "after@gmail.com", " New Name ");

        Assert.Equal(id, user.Id);
        Assert.Equal("abc", user.GoogleSubject);
        Assert.Equal("after@gmail.com", user.Email);
        Assert.Equal("New Name", user.DisplayName);
        Assert.Equal(UserRole.Member, user.Role);
        Assert.NotNull(user.UpdatedAtUtc);
    }

    [Fact]
    public void Same_email_does_not_allow_a_different_subject_to_update_a_profile()
    {
        var user = User.CreateMember("abc", "same@gmail.com", "Original");
        Assert.Throws<InvalidOperationException>(() => user.SyncGoogleProfile("ABC", user.Email, "Different"));
        Assert.Equal("Original", user.DisplayName);
        Assert.Null(user.UpdatedAtUtc);
    }

    [Fact]
    public void Profile_sync_does_not_reactivate_a_deactivated_member()
    {
        var user = User.CreateMember("abc", "same@gmail.com");
        user.Deactivate();
        Assert.Throws<InvalidOperationException>(() => user.SyncGoogleProfile("abc", user.Email, "Name"));
        Assert.False(user.IsActive);
    }

    [Fact]
    public void Owner_cannot_be_deactivated()
    {
        var owner = User.CreateOwner("owner", "owner@gmail.com");
        Assert.Equal(UserRole.Owner, owner.Role);
        Assert.Throws<InvalidOperationException>(() => owner.Deactivate());
        Assert.True(owner.IsActive);
    }
}