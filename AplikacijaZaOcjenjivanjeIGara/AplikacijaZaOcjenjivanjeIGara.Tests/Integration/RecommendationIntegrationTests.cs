using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Integration;

public class RecommendationIntegrationTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task RecommendAsync_FilterModeUsesRegisteredServicesAndAggregatesReviews()
    {
        var token = Guid.NewGuid().ToString("N");
        var gameName = $"{token}-Adventure";
        using var scope = factory.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IReviewRepository>();
        var service = scope.ServiceProvider.GetRequiredService<IRecommendationService>();
        await repository.AddAsync(Review(gameName, 8, genres: "Adventure, RPG", publisher: "Studio"));
        await repository.AddAsync(Review(gameName, 6, genres: "Puzzle; RPG", publisher: " "));
        await repository.AddAsync(Review($"{token}-Low Rated", 4));

        var result = await service.RecommendAsync(new RecommendationRequest(
            RecommendationMode.ByFilters,
            SearchTerm: token,
            MinimumScore: 7));

        var recommendation = Assert.Single(result);
        Assert.Equal(gameName, recommendation.GameName);
        Assert.Equal(7, recommendation.AverageScore);
        Assert.Equal(2, recommendation.ReviewCount);
        Assert.Equal("Adventure, Puzzle, RPG", recommendation.Genres);
        Assert.Equal("Studio", recommendation.Publisher);
    }

    [Fact]
    public async Task RecommendAsync_FriendModeUsesOnlyThatReviewersReviews()
    {
        var token = Guid.NewGuid().ToString("N");
        var friendGame = $"{token}-Friend Game";
        using var scope = factory.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IReviewRepository>();
        var service = scope.ServiceProvider.GetRequiredService<IRecommendationService>();
        await repository.AddAsync(Review(friendGame, 9, reviewer: "Alex"));
        await repository.AddAsync(Review(friendGame, 7, reviewer: " alex "));
        await repository.AddAsync(Review($"{token}-Other Game", 10, reviewer: "Sam"));

        var result = await service.RecommendAsync(new RecommendationRequest(
            RecommendationMode.ByFriend,
            SearchTerm: token,
            ReviewerName: "ALEX"));

        var recommendation = Assert.Single(result);
        Assert.Equal(friendGame, recommendation.GameName);
        Assert.Equal(8, recommendation.AverageScore);
        Assert.Equal(2, recommendation.ReviewCount);
    }

    [Fact]
    public async Task RecommendAsync_TasteModeRanksSimilarGamesAndOmitsFavorites()
    {
        var token = Guid.NewGuid().ToString("N");
        var favorite = $"{token}-Favorite";
        var similar = $"{token}-Similar";
        var different = $"{token}-Different";
        using var scope = factory.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IReviewRepository>();
        var service = scope.ServiceProvider.GetRequiredService<IRecommendationService>();
        await repository.AddAsync(Review(favorite, 9));
        await repository.AddAsync(Review(similar, 9));
        await repository.AddAsync(Review(different, 2));

        var result = await service.RecommendAsync(new RecommendationRequest(
            RecommendationMode.ByTaste,
            SearchTerm: token,
            FavoriteGame: favorite));

        Assert.Equal([similar, different], result.Select(item => item.GameName));
        Assert.DoesNotContain(result, item => item.GameName == favorite);
        Assert.True(result[0].RecommendationScore > result[1].RecommendationScore);
    }

    private static GameReview Review(
        string name,
        int score,
        string? genres = null,
        string? publisher = null,
        string? reviewer = null) =>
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
