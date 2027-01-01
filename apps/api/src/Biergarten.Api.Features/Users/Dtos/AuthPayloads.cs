namespace Biergarten.Api.Features.Users.Dtos;

/// <summary>The response to a login or a token refresh.</summary>
public record LoginPayload(
    Guid UserAccountId,
    string Username,
    string RefreshToken,
    string AccessToken
);

/// <summary>The response to a registration.</summary>
public record RegistrationPayload(
    Guid UserAccountId,
    string Username,
    string RefreshToken,
    string AccessToken
);

/// <summary>The response to an account confirmation.</summary>
public record ConfirmationPayload(Guid UserAccountId, DateTime ConfirmedDate);

/// <summary>The request body that changes the username of the authenticated user.</summary>
/// <param name="NewUsername">
///     The new username, with 3 to 64 characters. The permitted characters are letters, numbers,
///     dots, underscores and hyphens.
/// </param>
public record UpdateUsernameRequest(string NewUsername);

/// <summary>The response to a username change.</summary>
public record UpdateUsernamePayload(Guid UserAccountId, string Username);

/// <summary>The request body that changes the email address of the authenticated user.</summary>
/// <param name="NewEmail">A valid email address, with a maximum of 128 characters.</param>
public record UpdateEmailRequest(string NewEmail);

/// <summary>The response to an email change.</summary>
/// <remarks>The new address stays unconfirmed until the user confirms it.</remarks>
public record UpdateEmailPayload(Guid UserAccountId, string Email, bool EmailConfirmed);

/// <summary>The request body that updates the profile fields of the authenticated user.</summary>
/// <param name="FirstName">The first name, with a maximum of 128 characters.</param>
/// <param name="LastName">The last name, with a maximum of 128 characters.</param>
/// <param name="DateOfBirth">The date of birth. The user must be 19 years old or older.</param>
public record UpdateProfileRequest(string FirstName, string LastName, DateTime DateOfBirth);

/// <summary>The response to a profile update.</summary>
public record UpdateProfilePayload(
    Guid UserAccountId,
    string FirstName,
    string LastName,
    DateTime DateOfBirth
);

/// <summary>The request body that changes the password of the authenticated user.</summary>
/// <param name="CurrentPassword">
///     The current password in plain text. The API checks it before the change.
/// </param>
/// <param name="NewPassword">
///     The new password in plain text, with a minimum of 8 characters. The password must contain an
///     uppercase letter, a lowercase letter, a number and a special character.
/// </param>
public record UpdatePasswordRequest(string CurrentPassword, string NewPassword);

/// <summary>The response to a password change.</summary>
public record UpdatePasswordPayload(Guid UserAccountId, DateTime ChangedAt);
