namespace Biergarten.Pipeline.Orchestration.Stages;

/// <summary>The numbers of records that one generation batch created and skipped.</summary>
public sealed record BatchCounts(int Generated, int Skipped);
