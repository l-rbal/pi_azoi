using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

public interface IRecommendationStrategy
{
    RecommendationMode Mode { get; }
    IReadOnlyList<GameRecommendation> Recommend(
        IReadOnlyList<GameReview> reviews,
        RecommendationRequest request);
}
