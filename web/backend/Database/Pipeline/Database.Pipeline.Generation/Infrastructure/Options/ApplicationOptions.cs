namespace Biergarten.Pipeline.Infrastructure.Options;

/// <summary>Root configuration for a pipeline run, bound from command-line arguments.</summary>
public sealed record ApplicationOptions(GeneratorOptions Generator, PipelineOptions Pipeline);
