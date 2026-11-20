namespace Biergarten.Pipeline.Infrastructure.Options;

public sealed record PipelineOptions(
    string PromptDirectory,
    int LocationCount,
    int? Seed,
    bool Truncate,
    bool SkipAvatarUpload = false
);
