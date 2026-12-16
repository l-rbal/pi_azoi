using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services.RatingStrategy;

public class StandardAverageRatingStrategy : IRatingCalculationStrategy
{
    public double CalculateOverallScore(GameReview review) =>
        (review.Graphics + review.Gameplay + review.Sound + review.Story) / 4.0;
}
