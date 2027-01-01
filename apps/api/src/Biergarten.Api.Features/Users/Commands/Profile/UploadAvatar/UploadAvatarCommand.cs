using MediatR;
using Microsoft.AspNetCore.Http;

namespace Biergarten.Api.Features.Users.Commands.Profile.UploadAvatar;

/// <summary>Uploads an avatar for a user account.</summary>
/// <remarks>The new avatar replaces the current one.</remarks>
public record UploadAvatarCommand(Guid UserAccountId, IFormFile File) : IRequest<Guid>;
