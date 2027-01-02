namespace Biergarten.Pipeline.Orchestration;

/// <summary>The numbers of records that one generation batch created and skipped.</summary>
public sealed record BatchCounts(int Generated, int Skipped);
