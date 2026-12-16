using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

public interface IRecommendationStrategyFactory
{
    IRecommendationStrategy Create(RecommendationMode mode);
}
