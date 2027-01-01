using Biergarten.Api.Features.Users.Repository;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Profile.UpdateLocation;

/// <summary>Handles <see cref="UpdateLocationCommand" />.</summary>
public class UpdateLocationHandler(IUserProfileRepository userProfileRepository)
    : IRequestHandler<UpdateLocationCommand>
{
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the user account has no profile, or when the city does not exist.
    /// </exception>
    public Task Handle(UpdateLocationCommand request, CancellationToken cancellationToken) =>
        userProfileRepository.UpdateLocationAsync(
            request.UserAccountId,
            request.CityId,
            cancellationToken
        );
}
