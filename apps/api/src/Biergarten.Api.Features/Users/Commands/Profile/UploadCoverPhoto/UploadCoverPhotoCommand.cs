using MediatR;
using Microsoft.AspNetCore.Http;

namespace Biergarten.Api.Features.Users.Commands.Profile.UploadCoverPhoto;

/// <summary>Uploads a cover photo for a user account.</summary>
/// <remarks>The new photo replaces the current one.</remarks>
public record UploadCoverPhotoCommand(Guid UserAccountId, IFormFile File) : IRequest<Guid>;
