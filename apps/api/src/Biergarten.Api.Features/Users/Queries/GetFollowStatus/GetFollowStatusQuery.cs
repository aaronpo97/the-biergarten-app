using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetFollowStatus;

/// <summary>Requests whether the viewer follows the specified user account.</summary>
public record GetFollowStatusQuery(Guid ViewerId, Guid UserAccountId) : IRequest<FollowStatusDto>;
