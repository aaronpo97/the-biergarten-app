namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>Selects the type of each generated brewery.</summary>
public interface IBreweryTypeStrategy
{
    /// <summary>Selects the type of the next brewery.</summary>
    /// <returns>
    ///     The name of a row of <c>Brewery.BreweryType</c> in the application database.
    /// </returns>
    string Next();
}
