using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.PhotoUpload.Repository;
using Biergarten.Storage;
using MediatR;

namespace Biergarten.Api.Features.PhotoUpload.Commands.UploadPhoto;

public class UploadPhotoHandler(
    IFileStorageProvider fileStorageProvider,
    IPhotoUploadRepository photoUploadRepository
) : IRequestHandler<UploadPhotoCommand, Guid>
{
    public async Task<Guid> Handle(UploadPhotoCommand request, CancellationToken cancellationToken)
    {
        Guid photoId = Guid.NewGuid();
        string key = $"{request.Key}/{photoId}";

        await using Stream stream = request.File.OpenReadStream();

        await fileStorageProvider.UploadAsync(
            key,
            stream,
            request.File.ContentType,
            cancellationToken
        );

        Photo photo = new()
        {
            PhotoId = photoId,
            Hyperlink = key,
            UploadedById = request.UploadedById,
        };

        await photoUploadRepository.CreateAsync(photo, cancellationToken);

        return photoId;
    }
}
