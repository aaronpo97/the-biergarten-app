namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>Identifiers and secrets provisioned for a generated user's account, produced by <c>IUserAccountProvisioner</c>.</summary>
/// <param name="AvatarKey">Storage key under which the generated avatar image is saved.</param>
/// <param name="PasswordHash">Hash of a generated seed password, ready to store directly; never the plaintext password.</param>
public sealed record ProvisionedUserAccount(
    Guid UserAccountId,
    Guid AvatarPhotoId,
    string AvatarKey,
    string PasswordHash
);
