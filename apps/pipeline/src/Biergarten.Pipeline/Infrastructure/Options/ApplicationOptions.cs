namespace Biergarten.Pipeline.Infrastructure.Options;

/// <summary>The configuration of a pipeline run, from the command line.</summary>
public sealed record ApplicationOptions(GeneratorOptions Generator, PipelineOptions Pipeline);
