using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetUserById;

/// <param name="UserAccountId">
///     The account to read. The result contains private fields, so send only the ID of the caller.
/// </param>
public record GetUserByIdQuery(Guid UserAccountId) : IRequest<UserAccountDto>;
