namespace Biergarten.Pipeline.Models;

public sealed record GenerationMetadata(Guid BatchId, string Model, string PromptVersion);
