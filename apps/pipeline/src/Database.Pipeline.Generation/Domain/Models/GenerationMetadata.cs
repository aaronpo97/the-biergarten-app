namespace Biergarten.Pipeline.Domain.Models;

/// <summary>Provenance recorded against a generated record, for tracing it back to the run that produced it.</summary>
/// <param name="BatchId">Identifier shared by every record generated in the same entity-type batch (for example, all users from one run).</param>
public sealed record GenerationMetadata(Guid BatchId, string Model, string PromptVersion);
