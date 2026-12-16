using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

public interface IRecommendationService
{
    Task<IReadOnlyList<GameRecommendation>> RecommendAsync(RecommendationRequest request);
}
