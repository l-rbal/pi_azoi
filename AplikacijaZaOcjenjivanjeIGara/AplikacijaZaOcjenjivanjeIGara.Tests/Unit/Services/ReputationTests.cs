using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using Moq;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Services;

public class ReputationCalculatorTests
{
    private readonly ReputationInput _input = new(ReviewCount: 3, Likes: 10, Dislikes: 2);

    [Fact]
    public void Calculate_DelegatesToStrategy()
    {
        // Strategija je mockana: kalkulator samo treba proslijediti ulaz i vratiti njen rezultat
        var strategy = new Mock<IReputationStrategy>();
        strategy.Setup(s => s.Calculate(_input)).Returns(42);

        var result = new ReputationCalculator(strategy.Object).Calculate(_input);

        Assert.Equal(42, result);
        strategy.Verify(s => s.Calculate(_input), Times.Once);
    }

    [Fact]
    public void SetStrategy_UsesNewStrategyFromThenOn()
    {
        var first = new Mock<IReputationStrategy>();
        var second = new Mock<IReputationStrategy>();
        second.Setup(s => s.Calculate(_input)).Returns(7);
        var calculator = new ReputationCalculator(first.Object);

        calculator.SetStrategy(second.Object);
        var result = calculator.Calculate(_input);

        Assert.Equal(7, result);
        first.Verify(s => s.Calculate(It.IsAny<ReputationInput>()), Times.Never);
    }
}

public class ReputationStrategyTests
{
    [Theory]
    [InlineData(0, 0, 0, 0)]
    [InlineData(3, 10, 2, 8)]
    [InlineData(1, 1, 5, -4)]
    public void Simple_IsLikesMinusDislikes(int reviews, int likes, int dislikes, int expected)
    {
        var result = new SimpleReputationStrategy().Calculate(new ReputationInput(reviews, likes, dislikes));

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(0, 0, 0, 0)]
    [InlineData(3, 10, 2, 29)]   // 3*5 + 10*2 - 2*3
    [InlineData(0, 0, 4, -12)]
    public void Weighted_UsesWeights(int reviews, int likes, int dislikes, int expected)
    {
        var result = new WeightedReputationStrategy().Calculate(new ReputationInput(reviews, likes, dislikes));

        Assert.Equal(expected, result);
    }
}
