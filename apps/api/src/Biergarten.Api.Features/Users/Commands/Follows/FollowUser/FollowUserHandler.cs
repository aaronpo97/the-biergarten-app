using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Repository;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Follows.FollowUser;

/// <summary>
///     Processes <see cref="FollowUserCommand" /> requests.
/// </summary>
public class FollowUserHandler(IUserFollowRepository userFollowRepository)
    : IRequestHandler<FollowUserCommand>
{
    /// <summary>Records the follow.</summary>
    /// <remarks>The repository checks in the same batch that the target exists.</remarks>
    /// <exception cref="ValidationException">
    ///     Thrown when the caller tries to follow itself.
    /// </exception>
    /// <exception cref="NotFoundException">Thrown when the target user does not exist.</exception>
    public async Task Handle(FollowUserCommand request, CancellationToken cancellationToken)
    {
        if (request.FollowerId == request.FollowingId)
            throw new ValidationException("You cannot follow your own account");

        await userFollowRepository.FollowAsync(
            request.FollowerId,
            request.FollowingId,
            cancellationToken
        );
    }
}
