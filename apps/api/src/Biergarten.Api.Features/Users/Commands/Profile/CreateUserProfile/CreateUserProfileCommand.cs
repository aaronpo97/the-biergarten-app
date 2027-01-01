using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Profile.CreateUserProfile;

/// <summary>Creates the profile of a user account.</summary>
public record CreateUserProfileCommand(Guid UserAccountId, string Biography) : IRequest<Guid>;
