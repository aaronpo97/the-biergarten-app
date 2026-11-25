using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetFollowStatus;

public record GetFollowStatusQuery(Guid ViewerId, Guid UserAccountId) : IRequest<FollowStatusDto>;
