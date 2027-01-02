using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Orchestration.Stages;

/// <summary>The users that the user stage exported, and the counts of the stage.</summary>
public sealed record UserStageResult(IReadOnlyList<UserRecord> Users, BatchCounts Counts);
