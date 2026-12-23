using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using Moq;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Services;

public class RecommendationServiceTests
{
    [Fact]
    public async Task RecommendAsync_UsesRequestedStrategyAndAppliesFilters()
    {
        var review = new GameReview { GameName = "Space Quest", Graphics = 8, Gameplay = 8, Sound = 8, Story = 8 };
        var strategy = new Mock<IRecommendationStrategy>();
        strategy.SetupGet(item => item.Mode).Returns(RecommendationMode.ByFilters);
        strategy.Setup(item => item.Recommend(It.IsAny<IReadOnlyList<GameReview>>(), It.IsAny<RecommendationRequest>()))
            .Returns([
                new GameRecommendation("Space Quest", 8, 2, 8),
                new GameRecommendation("Space Puzzle", 6, 2, 6),
                new GameRecommendation("Ocean Quest", 9, 2, 9)
            ]);
        var repository = new Mock<IReviewRepository>();
        repository.Setup(item => item.GetAllAsync()).ReturnsAsync([review]);
        var strategyFactory = new Mock<IRecommendationStrategyFactory>();
        strategyFactory.Setup(item => item.Create(RecommendationMode.ByFilters)).Returns(strategy.Object);
        var service = new RecommendationService(repository.Object, strategyFactory.Object);
        var request = new RecommendationRequest(
            RecommendationMode.ByFilters,
            SearchTerm: "Space",
            MinimumScore: 7);

        var result = await service.RecommendAsync(request);

        Assert.Equal(["Space Quest"], result.Select(item => item.GameName));
        repository.Verify(item => item.GetAllAsync(), Times.Once);
        strategyFactory.Verify(item => item.Create(RecommendationMode.ByFilters), Times.Once);
        strategy.Verify(item => item.Recommend(
            It.Is<IReadOnlyList<GameReview>>(reviews => reviews.Count == 1 && reviews[0] == review), request), Times.Once);
    }

    [Fact]
    public async Task RecommendAsync_NullRequest_ThrowsWithoutCallingDependencies()
    {
        var repository = new Mock<IReviewRepository>();
        var strategyFactory = new Mock<IRecommendationStrategyFactory>();
        var service = new RecommendationService(repository.Object, strategyFactory.Object);

        await Assert.ThrowsAsync<ArgumentNullException>(() => service.RecommendAsync(null!));

        repository.Verify(item => item.GetAllAsync(), Times.Never);
        strategyFactory.Verify(item => item.Create(It.IsAny<RecommendationMode>()), Times.Never);
    }

    [Fact]
    public async Task RecommendAsync_InvalidScoreRange_ThrowsWithoutReadingReviews()
    {
        var repository = new Mock<IReviewRepository>();
        var strategyFactory = new Mock<IRecommendationStrategyFactory>();
        var service = new RecommendationService(repository.Object, strategyFactory.Object);
        var request = new RecommendationRequest(RecommendationMode.ByFilters, MinimumScore: 8, MaximumScore: 7);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.RecommendAsync(request));

        repository.Verify(item => item.GetAllAsync(), Times.Never);
        strategyFactory.Verify(item => item.Create(It.IsAny<RecommendationMode>()), Times.Never);
    }
}

public class RecommendationFilterDecoratorTests
{
    [Fact]
    public void Recommend_AppliesMetadataAndPlaytimeFilters()
    {
        var candidate = new GameRecommendation(
            "Mystic Journey", 8, 3, 8,
            Publisher: "North Studio",
            Developer: "Indie Team",
            Genres: "Adventure, RPG",
            Platform: "PC",
            Difficulty: "Normal",
            MainStoryHours: 18,
            CompletionistHours: 35,
            ReleaseYear: 2022);
        var strategy = new Mock<IRecommendationStrategy>();
        strategy.SetupGet(item => item.Mode).Returns(RecommendationMode.ByFilters);
        strategy.Setup(item => item.Recommend(It.IsAny<IReadOnlyList<GameReview>>(), It.IsAny<RecommendationRequest>()))
            .Returns([candidate]);
        var decorator = new RecommendationFilterDecorator(strategy.Object);
        var request = new RecommendationRequest(
            RecommendationMode.ByFilters,
            Genre: "rpg",
            Platform: "pc",
            MaximumMainStoryHours: 20,
            MinimumReleaseYear: 2020);

        var result = decorator.Recommend([], request);

        Assert.Equal([candidate], result);
        Assert.Equal(RecommendationMode.ByFilters, decorator.Mode);
    }

    [Fact]
    public void Recommend_ExcludesItemsOutsideRequestedFilters()
    {
        var strategy = new Mock<IRecommendationStrategy>();
        strategy.SetupGet(item => item.Mode).Returns(RecommendationMode.ByFilters);
        strategy.Setup(item => item.Recommend(It.IsAny<IReadOnlyList<GameReview>>(), It.IsAny<RecommendationRequest>()))
            .Returns([new GameRecommendation("Mystic Journey", 8, 1, 8, Platform: "Console")]);
        var decorator = new RecommendationFilterDecorator(strategy.Object);

        var result = decorator.Recommend(
            [],
            new RecommendationRequest(RecommendationMode.ByFilters, Platform: "PC"));

        Assert.Empty(result);
    }
}

public class RecommendationStrategyTests
{
    [Fact]
    public void FilterRecommendationStrategy_GroupsGamesAndCombinesMetadata()
    {
        var strategy = new FilterRecommendationStrategy();
        var reviews = new[]
        {
            Review("Mystic Journey", 8, genres: "Adventure, RPG", publisher: "North Studio"),
            Review("mystic journey", 6, genres: "RPG; Puzzle")
        };

        var result = strategy.Recommend(reviews, new RecommendationRequest(RecommendationMode.ByFilters));

        var recommendation = Assert.Single(result);
        Assert.Equal("mystic journey", recommendation.GameName.ToLowerInvariant());
        Assert.Equal(7, recommendation.AverageScore);
        Assert.Equal(2, recommendation.ReviewCount);
        Assert.Equal("Adventure, Puzzle, RPG", recommendation.Genres);
        Assert.Equal("North Studio", recommendation.Publisher);
    }

    [Fact]
    public void TasteRecommendationStrategy_RanksGamesBySimilarityAndExcludesFavorites()
    {
        var strategy = new TasteRecommendationStrategy();
        var reviews = new[]
        {
            Review("Favorite Game", 9),
            Review("Similar Game", 9),
            Review("Different Game", 2)
        };
        var request = new RecommendationRequest(
            RecommendationMode.ByTaste,
            FavoriteGames: [" favorite game ", "FAVORITE GAME"]);

        var result = strategy.Recommend(reviews, request);

        Assert.Equal(["Similar Game", "Different Game"], result.Select(item => item.GameName));
        Assert.All(result, item => Assert.InRange(item.RecommendationScore, 0, 10));
    }

    [Fact]
    public void TasteRecommendationStrategy_WithoutMatchingFavorite_ReturnsNoRecommendations()
    {
        var strategy = new TasteRecommendationStrategy();

        var result = strategy.Recommend(
            [Review("Available Game", 8)],
            new RecommendationRequest(RecommendationMode.ByTaste, FavoriteGame: "Missing Game"));

        Assert.Empty(result);
    }

    [Fact]
    public void FriendRecommendationStrategy_UsesOnlyMatchingReviewers()
    {
        var strategy = new FriendRecommendationStrategy();
        var reviews = new[]
        {
            Review("Friend Game", 9, reviewer: "  Alex "),
            Review("Other Game", 10, reviewer: "Sam"),
            Review("Friend Game", 7, reviewer: "alex")
        };

        var result = strategy.Recommend(
            reviews,
            new RecommendationRequest(RecommendationMode.ByFriend, ReviewerName: " alex "));

        var recommendation = Assert.Single(result);
        Assert.Equal("Friend Game", recommendation.GameName);
        Assert.Equal(8, recommendation.AverageScore);
        Assert.Equal(2, recommendation.ReviewCount);
    }

    [Fact]
    public void FriendRecommendationStrategy_WithoutReviewer_ReturnsNoRecommendations()
    {
        var strategy = new FriendRecommendationStrategy();

        var result = strategy.Recommend(
            [Review("Available Game", 8, reviewer: "Alex")],
            new RecommendationRequest(RecommendationMode.ByFriend));

        Assert.Empty(result);
    }

    [Fact]
    public void RecommendationStrategyFactory_ResolvesEachModeAndRejectsUnsupportedMode()
    {
        IRecommendationStrategy[] strategies =
        [
            new FilterRecommendationStrategy(),
            new TasteRecommendationStrategy(),
            new FriendRecommendationStrategy()
        ];
        var factory = new RecommendationStrategyFactory(strategies);

        Assert.IsType<FilterRecommendationStrategy>(factory.Create(RecommendationMode.ByFilters));
        Assert.IsType<TasteRecommendationStrategy>(factory.Create(RecommendationMode.ByTaste));
        Assert.IsType<FriendRecommendationStrategy>(factory.Create(RecommendationMode.ByFriend));
        Assert.Throws<ArgumentOutOfRangeException>(() => factory.Create((RecommendationMode)999));
    }

    private static GameReview Review(string name, int score, string? genres = null, string? publisher = null, string? reviewer = null) =>
        new()
        {
            GameName = name,
            Graphics = score,
            Gameplay = score,
            Sound = score,
            Story = score,
            Genres = genres,
            Publisher = publisher,
            ReviewerName = reviewer
        };
}
