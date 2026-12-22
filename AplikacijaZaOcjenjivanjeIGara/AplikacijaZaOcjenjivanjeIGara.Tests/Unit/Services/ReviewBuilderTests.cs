using AplikacijaZaOcjenjivanjeIGara.Services;
using Xunit;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit;

public class ReviewBuilderTests
{
    [Fact]
    public void Build_WithValidData_CreatesReview()
    {
        var review = new ReviewBuilder("Elden Ring", "Odlična igra.")
            .WithSegmentScores(9, 10, 9, 8)
            .WithSystemSpecs("RTX 4070, 32GB RAM")
            .AsFreeCopy(false)
            .AsVerifiedOwner(true)
            .WithCoAuthors(["Ana", "Marko"])
            .Build();

        Assert.Equal("Elden Ring", review.GameName);
        Assert.Equal(9, review.Graphics);
        Assert.Equal(10, review.Gameplay);
        Assert.Equal(9, review.Sound);
        Assert.Equal(8, review.Story);
        Assert.Equal("RTX 4070, 32GB RAM", review.PcSpecs);
        Assert.False(review.ReceivedForFree);
        Assert.Equal("Odlična igra.", review.Text);
    }

    [Fact]
    public void Build_WithoutSegmentScores_ThrowsInvalidOperationException()
    {
        var builder = new ReviewBuilder("Hades", "Super roguelike.");

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void WithSegmentScores_OutOfRange_ThrowsArgumentOutOfRangeException(int invalidScore)
    {
        var builder = new ReviewBuilder("Hades", "Super roguelike.");

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            builder.WithSegmentScores(invalidScore, 8, 8, 8));
    }

    [Fact]
    public void Constructor_EmptyGameName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new ReviewBuilder("   ", "Tekst"));
    }
}
