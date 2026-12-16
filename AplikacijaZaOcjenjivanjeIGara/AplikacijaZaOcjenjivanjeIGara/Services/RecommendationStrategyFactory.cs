using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public sealed class RecommendationStrategyFactory(IEnumerable<IRecommendationStrategy> strategies)
    : IRecommendationStrategyFactory
{
    private readonly IReadOnlyDictionary<RecommendationMode, IRecommendationStrategy> _strategies =
        strategies.ToDictionary(strategy => strategy.Mode);

    public IRecommendationStrategy Create(RecommendationMode mode) =>
        _strategies.TryGetValue(mode, out var strategy)
            ? strategy
            : throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unsupported recommendation mode.");
}
