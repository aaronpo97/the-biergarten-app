using MediatR;
using Microsoft.AspNetCore.Http;

namespace Biergarten.Api.Features.PhotoUpload.Commands.UploadPhoto;

/// <summary>Uploads a photo to storage and records it.</summary>
/// <remarks>
///     The storage key is <c>{Key}/{generated photo ID}</c>. Handlers of other features send this
///     command, because this feature has no controller.
/// </remarks>
public record UploadPhotoCommand(Guid UploadedById, string Key, IFormFile File) : IRequest<Guid>;
