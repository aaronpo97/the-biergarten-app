using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.PhotoUpload.Commands.UploadPhoto;
using Biergarten.Api.Features.Users.Repository;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Profile.UploadAvatar;

/// <summary>Handles <see cref="UploadAvatarCommand" />.</summary>
/// <remarks>
///     The handler uploads the file with <see cref="UploadPhotoCommand" /> and then makes the photo
///     the active avatar.
/// </remarks>
public class UploadAvatarHandler(IMediator mediator, IUserProfileRepository userProfileRepository)
    : IRequestHandler<UploadAvatarCommand, Guid>
{
    public async Task<Guid> Handle(UploadAvatarCommand request, CancellationToken cancellationToken)
    {
        Guid photoId = await mediator.Send(
            new UploadPhotoCommand(
                request.UserAccountId,
                $"avatars/{request.UserAccountId}",
                request.File
            ),
            cancellationToken
        );

        await userProfileRepository.SaveAvatarAsync(
            request.UserAccountId,
            photoId,
            cancellationToken
        );

        return photoId;
    }
}
