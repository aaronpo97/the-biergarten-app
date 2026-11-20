namespace Biergarten.Pipeline.Domain.Models.Users;

public sealed record ProvisionedUserAccount(
    Guid UserAccountId,
    Guid AvatarPhotoId,
    string AvatarKey,
    string PasswordHash
);
