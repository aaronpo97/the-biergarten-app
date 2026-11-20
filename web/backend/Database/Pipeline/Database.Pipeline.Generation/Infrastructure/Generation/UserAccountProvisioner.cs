using Biergarten.Pipeline.Domain.Models.Users;
using Features.PhotoUpload.Services;
using Shared.Security;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Provisions a user account by generating a seed password hash and a procedurally generated avatar image.</summary>
public sealed class UserAccountProvisioner(
    IPasswordInfrastructure passwordInfrastructure,
    IFileStorageProvider fileStorageProvider
) : IUserAccountProvisioner
{
    /// <inheritdoc />
    public async Task<ProvisionedUserAccount> ProvisionAsync(
        CancellationToken cancellationToken = default
    )
    {
        Guid userAccountId = Guid.NewGuid();
        Guid avatarPhotoId = Guid.NewGuid();
        string avatarKey = $"avatars/{userAccountId}/{avatarPhotoId}";

        string passwordHash = passwordInfrastructure.Hash(SeedPasswordGenerator.Generate());

        byte[] avatarPng = AvatarGenerator.GeneratePng(userAccountId);
        await using MemoryStream stream = new(avatarPng);
        await fileStorageProvider.UploadAsync(avatarKey, stream, "image/png", cancellationToken);

        return new ProvisionedUserAccount(userAccountId, avatarPhotoId, avatarKey, passwordHash);
    }
}
