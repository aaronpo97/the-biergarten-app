using Biergarten.Pipeline.Infrastructure.Generation;
using Biergarten.Pipeline.Orchestration.Strategies;

namespace Biergarten.Pipeline.Orchestration;

/// <summary>The strategies that choose which cities, personas, styles and brewery traits a run uses.</summary>
public sealed record PipelineStrategies(
    IBreweryOwnerStrategy BreweryOwner,
    ICitySamplingStrategy CitySampling,
    IUserPersonaStrategy UserPersona,
    IBeerStyleStrategy BeerStyle,
    IFoundedYearStrategy FoundedYear,
    IBreweryTypeStrategy BreweryType
);
