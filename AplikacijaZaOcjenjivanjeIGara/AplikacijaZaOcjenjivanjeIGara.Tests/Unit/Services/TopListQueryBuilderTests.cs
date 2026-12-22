using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Services;

public class TopListQueryBuilderTests
{
    [Fact]
    public void Build_WithoutSettings_UsesDefaults()
    {
        var query = new TopListQueryBuilder().Build();

        Assert.Empty(query.Genres);
        Assert.Empty(query.Tags);
        Assert.Equal(TimePeriod.AllTime, query.Period);
        Assert.Equal(ReviewerType.All, query.ReviewerType);
        Assert.Equal(10, query.Limit);
    }

    [Fact]
    public void Build_WithAllSettings_ContainsEverything()
    {
        var query = new TopListQueryBuilder()
            .WithGenre("RPG")
            .WithGenre("Strategy")
            .WithTag("NO-AI")
            .InPeriod(TimePeriod.Month)
            .RatedBy(ReviewerType.OfficialReviewer)
            .Take(25)
            .Build();

        Assert.Equal(["RPG", "Strategy"], query.Genres);
        Assert.Equal(["NO-AI"], query.Tags);
        Assert.Equal(TimePeriod.Month, query.Period);
        Assert.Equal(ReviewerType.OfficialReviewer, query.ReviewerType);
        Assert.Equal(25, query.Limit);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    [InlineData(-5)]
    public void Take_OutOfRange_Throws(int limit)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TopListQueryBuilder().Take(limit));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Take_BoundaryValues_Allowed(int limit)
    {
        Assert.Equal(limit, new TopListQueryBuilder().Take(limit).Build().Limit);
    }

    [Fact]
    public void Build_ResultIsNotAffectedByLaterBuilderChanges()
    {
        var builder = new TopListQueryBuilder().WithTag("NO-AI");
        var query = builder.Build();

        builder.WithTag("RPG");

        Assert.Equal(["NO-AI"], query.Tags);
    }
}
