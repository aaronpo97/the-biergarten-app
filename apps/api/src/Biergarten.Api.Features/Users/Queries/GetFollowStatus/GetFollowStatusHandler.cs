using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Repository;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetFollowStatus;

public class GetFollowStatusHandler(IUserFollowRepository userFollowRepository)
    : IRequestHandler<GetFollowStatusQuery, FollowStatusDto>
{
    public async Task<FollowStatusDto> Handle(
        GetFollowStatusQuery request,
        CancellationToken cancellationToken
    ) =>
        new(
            await userFollowRepository.IsFollowingAsync(
                request.ViewerId,
                request.UserAccountId,
                cancellationToken
            )
        );
}
