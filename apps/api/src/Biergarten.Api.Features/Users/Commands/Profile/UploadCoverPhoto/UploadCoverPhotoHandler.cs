using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.PhotoUpload.Commands.UploadPhoto;
using Biergarten.Api.Features.Users.Repository;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Profile.UploadCoverPhoto;

/// <summary>
///     Handles <see cref="UploadCoverPhotoCommand" />: uploads the photo via
///     <see cref="UploadPhotoCommand" />, then saves the <see cref="UserCoverPhoto" /> record,
///     replacing any existing cover photo for the user.
/// </summary>
public class UploadCoverPhotoHandler(
    IMediator mediator,
    IUserProfileRepository userProfileRepository
) : IRequestHandler<UploadCoverPhotoCommand, Guid>
{
    public async Task<Guid> Handle(
        UploadCoverPhotoCommand request,
        CancellationToken cancellationToken
    )
    {
        Guid photoId = await mediator.Send(
            new UploadPhotoCommand(
                request.UserAccountId,
                $"covers/{request.UserAccountId}",
                request.File
            ),
            cancellationToken
        );

        await userProfileRepository.SaveCoverPhotoAsync(
            request.UserAccountId,
            photoId,
            cancellationToken
        );

        return photoId;
    }
}
