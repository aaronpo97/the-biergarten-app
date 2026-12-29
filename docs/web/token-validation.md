---
title: JWT token validation architecture
description: 'JWT token validation architecture for access, refresh, and confirmation tokens.'
lastUpdated: 2026-12-28
tags:
  - jwt
  - authentication
  - security
  - tokens
---

## Overview

The Biergarten API validates JSON Web Tokens (JWTs) across three token types:

| Token Type              | Lifetime   | Purpose                     |
| ----------------------- | ---------- | --------------------------- |
| **Access Tokens**       | 1 hour     | API authentication          |
| **Refresh Tokens**      | 21 days    | Obtaining new access tokens |
| **Confirmation Tokens** | 30 minutes | Email confirmation          |

The `TokenServiceExpirationHours` constants set the lifetime in each token.
Validation uses the framework default `TokenValidationParameters.ClockSkew` of five minutes.
The API accepts an access token or a confirmation token for approximately five minutes after its expiry.
A refresh token must also be before the `Expiry` of its database record, which has no grace period.

## Components

### Infrastructure layer

#### [ITokenInfrastructure](https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/development/apps/api/src/Biergarten.Api.Features/Users/Services/ITokenInfrastructure.cs)

Low-level JWT operations.

**Methods:**

- `GenerateJwt()` - Creates signed JWT tokens
- `ValidateJwtAsync()` - Validates token signature, expiration, and format

**Implementation:**
[JwtInfrastructure.cs](https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/development/apps/api/src/Biergarten.Api.Features/Users/Services/JwtInfrastructure.cs)

- Uses Microsoft.IdentityModel.JsonWebTokens.JsonWebTokenHandler
- Algorithm: HS256 (HMAC-SHA256)
- Validates token lifetime, signature, and well-formedness

### Biergarten.Api.Features.Users slice

#### [ITokenService](https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/development/apps/api/src/Biergarten.Api.Features/Users/Services/ITokenService.cs)

Token generation and validation live on the same slice-internal service.

**Generation methods:**

- `GenerateAccessToken(Guid userId, string username)` - Creates 1-hour access
  token
- `GenerateRefreshToken(Guid userId, string username)` - Creates 21-day refresh
  token
- `GenerateConfirmationToken(Guid userId, string username)` - Creates 30-minute
  confirmation token

**Validation methods:**

- `ValidateRefreshTokenAsync(string token)` - Validates refresh tokens
- `ValidateConfirmationTokenAsync(string token)` - Validates confirmation tokens

Access-token validation bypasses `ITokenService`:
`JwtAuthenticationHandler` (the host-level auth middleware) calls
`ITokenInfrastructure.ValidateJwtAsync()` directly.

**Returns (validation):** `ValidatedToken` record containing:

- `UserId` (Guid)
- `Username` (string)
- `Principal` (ClaimsPrincipal) - Full JWT claims

**Implementation:**
[TokenService.cs](https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/development/apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs)

- Reads token secrets from configuration (the `ACCESS_TOKEN_SECRET`, `REFRESH_TOKEN_SECRET` and `CONFIRMATION_TOKEN_SECRET` keys)
- Extracts and validates claims (Sub, UniqueName)
- Throws `UnauthorizedException` on validation failure

`TokenService` and the lower-level `ITokenInfrastructure` (JWT
signing/verification) it depends on are both registered by `Biergarten.Api.Features.Users`' own
`AddFeaturesUsers()` extension method. `JwtAuthenticationHandler` (host-level
auth middleware) also depends on `ITokenInfrastructure` directly, resolving it
from the same DI container.

### Integration points

#### [ConfirmUserHandler](https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/development/apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/ConfirmUser/ConfirmUserHandler.cs)

**Flow:**

1. Receives confirmation token from user via `ConfirmUserCommand`
2. Calls `ITokenService.ValidateConfirmationTokenAsync()`
3. Extracts user ID from validated token and looks it up via
   `UserManager<ApplicationUser>`
4. Marks the account confirmed via
   `IUserEmailStore<ApplicationUser>.SetEmailConfirmedAsync()`, then persists it
   via `UserManager<ApplicationUser>.UpdateAsync()`
5. Returns confirmation result

`UserManager<ApplicationUser>` and `IUserEmailStore<ApplicationUser>` are
ASP.NET Core Identity's abstractions. The app backs them with its own
`DapperUserStore` (see [Database](../../web/database/#database-error-handling)), which
persists against the existing `UserAccount`/`UserCredential`/`UserVerification`
tables via Dapper, consistent with the rest of the app's repository pattern.

#### [ResendConfirmationEmailHandler](https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/development/apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/ResendConfirmationEmail/ResendConfirmationEmailHandler.cs)

**Flow:**

1. Receives a user ID via `ResendConfirmationEmailCommand`
2. Looks up the user and checks they aren't already verified
3. Generates a fresh confirmation token via `ITokenService`
4. Publishes a `ConfirmationEmailResendRequestedNotification` over MediatR,
   handled by the `Biergarten.Api.Features.Emails` slice, which uses the notification
   type from the `Biergarten.Api.Features.Users` namespace (both slices are in the one
   `Biergarten.Api.Features` project)

#### [RefreshTokenHandler](https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/development/apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/RefreshToken/RefreshTokenHandler.cs)

**Flow:**

1. Receives a refresh token via `RefreshTokenCommand`
2. Delegates to `ITokenService.RefreshTokenAsync()`, which validates the token,
   retrieves the user account, and issues a new access/refresh token pair
3. Maps the result onto `LoginPayload`

#### [AuthController](https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/development/apps/api/src/Biergarten.Api.Features/Users/Controllers/AuthController.cs)

**Endpoints:**

- `POST /api/auth/register` - Register new user (`[AllowAnonymous]`)
- `POST /api/auth/login` - Authenticate user (`[AllowAnonymous]`)
- `POST /api/auth/refresh` - Refresh access token (`[AllowAnonymous]`)

Also require a valid JWT bearer token, unlike the three above, even though the
caller isn't necessarily "logged in" yet in the usual sense — the controller's
class-level `[Authorize(AuthenticationSchemes = "JWT")]` applies to both since
neither opts out with `[AllowAnonymous]`:

- `POST /api/auth/confirm?token=...` - Confirm email
- `POST /api/auth/confirm/resend?userId=...` - Resend the confirmation email

Account management (require a valid access token; user ID comes from the token,
never the request body):

- `PATCH /api/auth/username` - Change the authenticated user's username
- `PATCH /api/auth/email` - Change the authenticated user's email address;
  resets `EmailConfirmed` to false, so the user must re-confirm via
  `POST /api/auth/confirm/resend`
- `PATCH /api/auth/password` - Change the authenticated user's password;
  requires the current password
- `PATCH /api/auth/profile` - Update the authenticated user's profile (first
  name, last name, date of birth)
- `DELETE /api/auth/account` - Permanently delete the authenticated user's
  account; blocked while the account still has associated posts, comments, or
  photos

## Validation security

### Token secrets

Three independent secrets enable:

- **Key rotation** - Rotate each secret type independently
- **Isolation** - Compromise of one secret doesn't affect others
- **Different expiration** - Different token types can expire at different rates

**Environment Variables:**

```bash
ACCESS_TOKEN_SECRET=...           # Signs 1-hour access tokens
REFRESH_TOKEN_SECRET=...          # Signs 21-day refresh tokens
CONFIRMATION_TOKEN_SECRET=...     # Signs 30-minute confirmation tokens
```

### Validation checks

All tokens are validated for:

1. **Signature Verification** - Token must be signed with correct secret
2. **Expiration** - Token must not be expired (checked against current time)

Refresh and confirmation tokens are also validated by `TokenService` for:

3. **Claims Presence** - Required claims (Sub, UniqueName) must be present
4. **Claims Format** - UserId claim must be a valid GUID

Refresh tokens have one more check:

5. **Server-Side Record** - The token's hash must be on record in
   `Auth.UserRefreshToken`, unrevoked and unexpired

An endpoint that reads the user ID from an access token rejects an ID that is not a valid GUID.

### Error handling

A token that fails validation gets HTTP 401 Unauthorized.
The message depends on the token type:

| Token                   | Source of the response                          | Message                                                                        |
| ----------------------- | ----------------------------------------------- | ------------------------------------------------------------------------------ |
| Access (Bearer header)  | `JwtAuthenticationHandler.HandleChallengeAsync` | One generic message: `"Unauthorized: Invalid or missing authentication token"` |
| Refresh or confirmation | `GlobalExceptionFilter`                         | The `UnauthorizedException` message, for example `"User account not found"`    |

A refresh request with no `X-Refresh-Token` header gets HTTP 400 Bad Request.

## Token lifecycle

### Access token lifecycle

| Step       | Description                                               |
| ---------- | --------------------------------------------------------- |
| Generation | During registration, login, and refresh (1-hour validity) |
| Usage      | Included in Authorization header on API requests          |
| Validation | Validated on protected endpoints                          |
| Expiration | Token becomes invalid after 1 hour                        |
| Refresh    | Use refresh token to obtain new access token              |

### Refresh token lifecycle

| Step       | Description                                                      |
| ---------- | ---------------------------------------------------------------- |
| Generation | During registration, login, and rotation (21-day validity)       |
| Storage    | Website server's `__session` cookie (httpOnly, signed)           |
| Usage      | Sent in the `X-Refresh-Token` header of `POST /api/auth/refresh` |
| Validation | Validated by `ITokenService.RefreshTokenAsync()`                 |
| Rotation   | New refresh token issued on successful refresh                   |
| Expiration | Token becomes invalid after 21 days                              |

### Confirmation token lifecycle

| Step       | Description                                                |
| ---------- | ---------------------------------------------------------- |
| Generation | During registration and resend (30-minute validity)        |
| Delivery   | Emailed to user in confirmation link                       |
| Usage      | The `/confirm` page posts the token to `/api/auth/confirm` |
| Known bug  | The email link opens `/users/confirm` (#892)               |
| Validation | Validated by `ConfirmUserHandler`                          |
| Completion | User account marked as confirmed                           |
| Expiration | Token becomes invalid after 30 minutes                     |

## Testing

The unit tests live in `Biergarten.Api.Features.Tests/Users/`.
The BDD features live in `Biergarten.Api.Specs/Features/`.

### Unit tests

**Services/TokenServiceValidationTests.cs**

- Happy path: Valid token extraction
- Error cases: invalid, expired and malformed tokens, as reported by a mocked
  `ITokenInfrastructure`. These cover how `TokenService` handles a validation
  failure; nothing here signs or validates a token with a real key.
- Missing/invalid claims scenarios

**Services/TokenServiceRefreshTests.cs**

- Successful refresh with valid token
- Invalid/expired refresh token rejection
- Non-existent user handling
- Old token revoked and its replacement inserted in one atomic repository call
- Rotation failure (old token already consumed) rejected with
  `UnauthorizedException`

**Commands/RefreshTokenHandlerTests.cs**

- Verifies the handler maps `ITokenService.RefreshTokenAsync()`'s result onto
  `LoginPayload`

**Commands/ConfirmUserHandlerTests.cs**

- Successful confirmation with valid token
- Token validation failures
- User not found scenarios

**Commands/ResendConfirmationEmailHandlerTests.cs**

- Sends a fresh confirmation email when the user exists and is unverified
- No-ops when the user doesn't exist or is already verified

### BDD tests (Reqnroll)

**TokenRefresh.feature**

- Successful token refresh
- Invalid/expired token rejection
- Missing token validation

**Confirmation.feature**

- Successful email confirmation
- Expired/tampered token rejection
- Missing token validation

**AccessTokenValidation.feature**

- Protected endpoint access token validation
- Invalid/expired access token rejection
- Token type mismatch (refresh used as access token)

## Future enhancements

### Stretch goals

1. **Full Reuse-Chain Invalidation** - Rotation and basic reuse rejection are
   implemented (`Auth.UserRefreshToken`, `TokenService.RefreshTokenAsync`) -
   still missing: invalidating every descendant token when reuse of an
   already-rotated token is detected, and logging suspicious activity

2. **Structured Logging** - Log token validation attempts - Track failed
   validation reasons - Alert on repeated validation failures (brute force
   detection)
