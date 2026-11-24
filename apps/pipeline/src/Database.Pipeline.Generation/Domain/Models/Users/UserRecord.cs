using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>A fully generated and provisioned user ready for export, combining identity, profile, and account data.</summary>
public sealed record UserRecord(
    City City,
    SampledName Name,
    GeneratedUser Profile,
    string Email,
    DateOnly DateOfBirth,
    GenerationMetadata Metadata,
    Guid UserAccountId,
    Guid AvatarPhotoId,
    string AvatarKey,
    string PasswordHash
);
