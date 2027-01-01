using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Follows.FollowUser;

/// <summary>Makes one user follow a different user.</summary>
/// <remarks>If the follow already exists, nothing changes.</remarks>
public record FollowUserCommand(Guid FollowerId, Guid FollowingId) : IRequest;
