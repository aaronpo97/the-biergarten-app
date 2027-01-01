using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Identity;
using Biergarten.Api.Features.Users.Repository;
using Biergarten.Storage;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Biergarten.Api.Features.Users.Queries.GetFollowing;

public class GetFollowingHandler(
    UserManager<ApplicationUser> userManager,
    IUserListRepository userListRepository,
    IFileStorageProvider fileStorageProvider
) : IRequestHandler<GetFollowingQuery, IEnumerable<FollowedUserDto>>
{
    public const int DefaultLimit = 50;
    public const int MaxLimit = 100;

    /// <exception cref="NotFoundException">Thrown when the user account does not exist.</exception>
    public async Task<IEnumerable<FollowedUserDto>> Handle(
        GetFollowingQuery request,
        CancellationToken cancellationToken
    )
    {
        ApplicationUser? user = await userManager.FindByIdAsync(request.UserAccountId.ToString());
        if (user is null)
            throw new NotFoundException($"User with ID {request.UserAccountId} not found");

        int limit = Math.Clamp(request.Limit ?? DefaultLimit, 1, MaxLimit);
        int offset = Math.Max(request.Offset ?? 0, 0);

        IEnumerable<FollowedUser> following = await userListRepository.GetFollowingAsync(
            request.UserAccountId,
            limit,
            offset,
            cancellationToken
        );
        return following.Select(f => f.ToFollowedUserDto(fileStorageProvider)).ToList();
    }
}
