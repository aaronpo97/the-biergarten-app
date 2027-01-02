namespace Biergarten.Pipeline.Orchestration;

/// <summary>Selects the founding year of each generated brewery.</summary>
public interface IFoundedYearStrategy
{
    /// <summary>Selects the founding year of the next brewery.</summary>
    short Next();
}
