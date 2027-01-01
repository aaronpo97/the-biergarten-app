using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Follows.UnfollowUser;

/// <summary>Removes a follow.</summary>
/// <remarks>If the follow does not exist, nothing changes.</remarks>
public record UnfollowUserCommand(Guid FollowerId, Guid FollowingId) : IRequest;
