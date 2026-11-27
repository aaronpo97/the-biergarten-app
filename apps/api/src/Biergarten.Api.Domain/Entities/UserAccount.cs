using System.Text.Json.Serialization;

namespace Biergarten.Api.Domain.Entities;

public sealed class UserAccount
{
    // PK
    public Guid UserAccountId { get; set; }

    // Attributes
    public string Username { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }

    // Audit Fields
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[]? RowVersion { get; set; }

    [JsonIgnore]
    public int FollowerCount { get; set; }

    [JsonIgnore]
    public int FollowingCount { get; set; }

    // Navigation properties
    public UserCredential? UserCredential { get; set; }
    public UserProfile? UserProfile { get; set; }

    // The avatar graph carries the storage key and uploader of the underlying Photo. Clients read
    // the avatar from PublicUserProfileDto.AvatarUrl, which is a signed URL.
    [JsonIgnore]
    public UserAvatar? UserAvatar { get; set; }

    // Same storage key and uploader as the avatar graph; clients read the cover photo from
    // PublicUserProfileDto.CoverPhotoUrl.
    [JsonIgnore]
    public UserCoverPhoto? UserCoverPhoto { get; set; }
}
