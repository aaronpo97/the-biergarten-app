namespace Biergarten.Pipeline.Domain.Models;

public sealed record GenerationMetadata(Guid BatchId, string Model, string PromptVersion);
