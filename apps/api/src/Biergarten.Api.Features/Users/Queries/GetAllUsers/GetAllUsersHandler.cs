using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Repository;
using Biergarten.Storage;
using MediatR;

namespace Biergarten.Api.Features.Users.Queries.GetAllUsers;

public class GetAllUsersHandler(
    IUserListRepository repository,
    IFileStorageProvider fileStorageProvider
) : IRequestHandler<GetAllUsersQuery, IEnumerable<PublicUserProfileDto>>
{
    public async Task<IEnumerable<PublicUserProfileDto>> Handle(
        GetAllUsersQuery request,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<UserAccount> users = await repository.GetAllAsync(
            request.Limit,
            request.Offset,
            cancellationToken
        );
        return users.Select(user => user.ToPublicProfileDto(fileStorageProvider));
    }
}
