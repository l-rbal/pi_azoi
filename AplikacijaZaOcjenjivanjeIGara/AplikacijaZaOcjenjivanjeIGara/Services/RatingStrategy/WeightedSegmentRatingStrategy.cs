using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services.RatingStrategy;

// Primjer ponderiranog izračuna: igrivost 35%, priča 30%, grafika 20%, zvuk 15%
public class WeightedSegmentRatingStrategy : IRatingCalculationStrategy
{
    public double CalculateOverallScore(GameReview review) =>
        review.Gameplay * 0.35 +
        review.Story * 0.30 +
        review.Graphics * 0.20 +
        review.Sound * 0.15;
}
