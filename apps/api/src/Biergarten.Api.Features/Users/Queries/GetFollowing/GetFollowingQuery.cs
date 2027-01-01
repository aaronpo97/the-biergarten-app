using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetFollowing;

/// <summary>Requests one page of the users that an account follows, newest follow first.</summary>
/// <param name="Limit">
///     The page size. The handler keeps the value in the range from 1 to
///     <see cref="GetFollowingHandler.MaxLimit" />. The value <see langword="null" /> means
///     <see cref="GetFollowingHandler.DefaultLimit" />.
/// </param>
/// <param name="Offset">
///     The number of results to skip. The value <see langword="null" /> means zero.
/// </param>
public record GetFollowingQuery(Guid UserAccountId, int? Limit, int? Offset)
    : IRequest<IEnumerable<FollowedUserDto>>;
