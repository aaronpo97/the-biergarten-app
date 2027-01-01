using Biergarten.Api.Features.Users.Repository;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Profile.UpdateBiography;

/// <summary>Handles <see cref="UpdateBiographyCommand" />.</summary>
public class UpdateBiographyHandler(IUserProfileRepository userProfileRepository)
    : IRequestHandler<UpdateBiographyCommand>
{
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the user account has no profile.
    /// </exception>
    public Task Handle(UpdateBiographyCommand request, CancellationToken cancellationToken) =>
        userProfileRepository.UpdateBiographyAsync(
            request.UserAccountId,
            request.Biography,
            cancellationToken
        );
}
