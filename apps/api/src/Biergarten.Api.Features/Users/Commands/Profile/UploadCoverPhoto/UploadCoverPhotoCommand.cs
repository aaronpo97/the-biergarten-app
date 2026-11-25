using MediatR;
using Microsoft.AspNetCore.Http;

namespace Biergarten.Api.Features.Users.Commands.Profile.UploadCoverPhoto;

/// <summary>
///    Uploads a new cover photo for a user account, replacing any existing cover photo.
/// </summary>
public record UploadCoverPhotoCommand(Guid UserAccountId, IFormFile File) : IRequest<Guid>;
