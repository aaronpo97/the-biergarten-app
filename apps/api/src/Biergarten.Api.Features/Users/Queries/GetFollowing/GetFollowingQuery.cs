using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetFollowing;

public record GetFollowingQuery(Guid UserAccountId, int? Limit, int? Offset)
    : IRequest<IEnumerable<FollowedUserDto>>;
