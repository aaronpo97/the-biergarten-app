namespace Biergarten.Pipeline.Models.Users;

public sealed record ProvisionedUserAccount(
    Guid UserAccountId,
    Guid AvatarPhotoId,
    string AvatarKey,
    string PasswordHash
);
