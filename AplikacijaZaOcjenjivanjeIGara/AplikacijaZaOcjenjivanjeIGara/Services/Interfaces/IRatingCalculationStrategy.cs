using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

public interface IRatingCalculationStrategy
{
    double CalculateOverallScore(GameReview review);
}
