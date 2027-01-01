namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>A generation that is ready to run.</summary>
/// <remarks>The caller can save the prompt before it starts the call.</remarks>
/// <param name="UserPrompt">
///     The first user message of <paramref name="RunAsync" />, or <see langword="null" /> when the
///     generator uses no prompt.
/// </param>
/// <param name="RunAsync">Runs the generation and returns the valid result.</param>
public sealed record GenerationCall<T>(
    string? UserPrompt,
    Func<CancellationToken, Task<T>> RunAsync
);
