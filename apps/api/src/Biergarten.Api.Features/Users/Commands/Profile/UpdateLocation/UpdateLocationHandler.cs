using Biergarten.Api.Features.Users.Repository;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Profile.UpdateLocation;

/// <summary>Handles <see cref="UpdateLocationCommand" /> by updating the stored city.</summary>
public class UpdateLocationHandler(IUserProfileRepository userProfileRepository)
    : IRequestHandler<UpdateLocationCommand>
{
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when no user profile exists for the given user account, or when the command names
    ///     a city that does not exist.
    /// </exception>
    public Task Handle(UpdateLocationCommand request, CancellationToken cancellationToken) =>
        userProfileRepository.UpdateLocationAsync(
            request.UserAccountId,
            request.CityId,
            cancellationToken
        );
}
