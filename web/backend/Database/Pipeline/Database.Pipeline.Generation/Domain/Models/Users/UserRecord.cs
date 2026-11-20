using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Domain.Models.Users;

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
