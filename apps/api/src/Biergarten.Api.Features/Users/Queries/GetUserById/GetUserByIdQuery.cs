using Biergarten.Api.Domain.Entities;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetUserById;

/// <param name="UserAccountId">
/// The account to fetch. This query returns private fields, including <c>Email</c>.
/// </param>
public record GetUserByIdQuery(Guid UserAccountId) : IRequest<UserAccount>;
