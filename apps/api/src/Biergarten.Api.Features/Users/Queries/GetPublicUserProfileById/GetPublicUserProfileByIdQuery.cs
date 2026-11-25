using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetPublicUserProfileById;

public record GetPublicUserProfileByIdQuery(Guid UserAccountId) : IRequest<PublicUserProfileDto>;
