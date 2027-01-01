namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>The identifiers and secrets of a generated user account.</summary>
/// <param name="AvatarKey">The storage key of the avatar image.</param>
/// <param name="PasswordHash">
///     The hash of a generated password. The pipeline does not keep the plain-text password.
/// </param>
public sealed record ProvisionedUserAccount(
    Guid UserAccountId,
    Guid AvatarPhotoId,
    string AvatarKey,
    string PasswordHash
);
