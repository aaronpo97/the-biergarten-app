using Biergarten.Pipeline.Models;
using Biergarten.Pipeline.Models.Cities;

namespace Biergarten.Pipeline.Models.Users;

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
