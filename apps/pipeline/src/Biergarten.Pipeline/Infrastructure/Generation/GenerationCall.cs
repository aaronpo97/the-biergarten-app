namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>A prepared generation. The caller can save the prompt before it starts the call.</summary>
/// <param name="UserPrompt">The first user message that <paramref name="RunAsync" /> sends, or <see langword="null" /> when the generator uses no prompt.</param>
/// <param name="RunAsync">Runs the generation and returns the validated payload.</param>
public sealed record GenerationCall<T>(
    string? UserPrompt,
    Func<CancellationToken, Task<T>> RunAsync
);
