using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>A fully generated and provisioned user ready for export, combining identity, profile, and account data.</summary>
/// <param name="GenerationRequestId">Identifier of the request that generated the record.</param>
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
