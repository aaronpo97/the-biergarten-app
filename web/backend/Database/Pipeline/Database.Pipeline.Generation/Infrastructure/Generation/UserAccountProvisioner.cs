using Biergarten.Pipeline.Domain.Models.Users;
using Features.PhotoUpload.Services;
using Shared.Security;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>
///     Mints the app-side identity (user account id, avatar photo id and key, password hash) for a
///     generated user at generation time, so the staging row already carries everything the SQL
///     ETL needs to promote it verbatim.
/// </summary>
public sealed class UserAccountProvisioner(
    IPasswordInfrastructure passwordInfrastructure,
    IFileStorageProvider fileStorageProvider
) : IUserAccountProvisioner
{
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
