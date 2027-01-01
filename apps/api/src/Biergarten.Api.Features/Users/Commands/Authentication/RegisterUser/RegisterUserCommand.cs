using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Authentication.RegisterUser;

/// <summary>Registers a user account.</summary>
/// <remarks>The request body of <c>POST /api/auth/register</c> binds to this type.</remarks>
/// <param name="Username">
///     The username, with 3 to 64 characters. The permitted characters are letters, numbers, dots,
///     underscores and hyphens.
/// </param>
/// <param name="FirstName">The first name, with a maximum of 128 characters.</param>
/// <param name="LastName">The last name, with a maximum of 128 characters.</param>
/// <param name="Email">A valid email address, with a maximum of 128 characters.</param>
/// <param name="DateOfBirth">The date of birth. The user must be 19 years old or older.</param>
/// <param name="Password">
///     The password in plain text, with a minimum of 8 characters. The password must contain an
///     uppercase letter, a lowercase letter, a number and a special character.
/// </param>
public record RegisterUserCommand(
    string Username,
    string FirstName,
    string LastName,
    string Email,
    DateTime DateOfBirth,
    string Password
) : IRequest<RegistrationPayload>;
