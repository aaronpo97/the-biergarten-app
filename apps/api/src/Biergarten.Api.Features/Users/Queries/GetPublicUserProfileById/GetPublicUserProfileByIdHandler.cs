using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Repository;
using Biergarten.Storage;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetPublicUserProfileById;

public class GetPublicUserProfileByIdHandler(
    IUserListRepository repository,
    IFileStorageProvider fileStorageProvider
) : IRequestHandler<GetPublicUserProfileByIdQuery, PublicUserProfileDto>
{
    /// <exception cref="NotFoundException">
    ///    Thrown when no user account exists with the given ID.
    /// </exception>
    public async Task<PublicUserProfileDto> Handle(
        GetPublicUserProfileByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        UserAccount? user = await repository.GetByIdAsync(request.UserAccountId, cancellationToken);
        if (user is null)
            throw new NotFoundException($"User with ID {request.UserAccountId} not found");
        return user.ToPublicProfileDto(fileStorageProvider);
    }
}
