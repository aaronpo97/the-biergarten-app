using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Repository;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetUserById;

public class GetUserByIdHandler(IUserListRepository repository)
    : IRequestHandler<GetUserByIdQuery, UserAccountDto>
{
    /// <exception cref="NotFoundException">
    ///    Thrown when no user account exists with the given ID.
    /// </exception>
    public async Task<UserAccountDto> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        UserAccount? user = await repository.GetByIdAsync(request.UserAccountId, cancellationToken);
        if (user is null)
            throw new NotFoundException($"User with ID {request.UserAccountId} not found");
        return user.ToAccountDto();
    }
}
