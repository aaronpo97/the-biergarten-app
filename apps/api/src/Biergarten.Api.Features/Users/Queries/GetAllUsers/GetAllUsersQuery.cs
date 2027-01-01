using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetAllUsers;

/// <summary>Requests one page of public profiles, newest account first.</summary>
/// <param name="Limit">The value <see langword="null" /> means no limit.</param>
/// <param name="Offset">The value <see langword="null" /> means zero.</param>
public record GetAllUsersQuery(int? Limit, int? Offset)
    : IRequest<IEnumerable<PublicUserProfileDto>>;
