using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>A generated user with an account, ready for export.</summary>
/// <param name="GenerationRequestId">The ID of the request that generated the record.</param>
public sealed record UserRecord(
    City City,
    SampledName Name,
    GeneratedUser Profile,
    string Email,
    DateOnly DateOfBirth,
    Guid GenerationRequestId,
    Guid UserAccountId,
    Guid AvatarPhotoId,
    string AvatarKey,
    string PasswordHash
);
