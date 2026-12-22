using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.RatingStrategy;
using Xunit;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit;

public class RatingStrategyTests
{
    [Fact]
    public void StandardAverageRatingStrategy_CalculatesArithmeticMean()
    {
        var review = new GameReview
        {
            Graphics = 8,
            Gameplay = 10,
            Sound = 6,
            Story = 8
        };
        var strategy = new StandardAverageRatingStrategy();

        var score = strategy.CalculateOverallScore(review);

        Assert.Equal(8.0, score, precision: 3);
    }

    [Fact]
    public void WeightedSegmentRatingStrategy_CalculatesWeightedScore()
    {
        var review = new GameReview
        {
            Graphics = 8,   // * 0.20 = 1.6
            Gameplay = 10,  // * 0.35 = 3.5
            Sound = 6,      // * 0.15 = 0.9
            Story = 8       // * 0.30 = 2.4
        };
        var strategy = new WeightedSegmentRatingStrategy();

        var score = strategy.CalculateOverallScore(review);

        Assert.Equal(8.4, score, precision: 3);
    }
}
