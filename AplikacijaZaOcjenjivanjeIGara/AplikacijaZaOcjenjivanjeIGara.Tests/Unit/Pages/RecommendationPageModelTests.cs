using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Pages;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Pages;
using Moq;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Pages;

public class RecommendationsByFiltersModelTests
{
    [Fact]
    public async Task OnGetAsync_ValidFiltersPassesRequestToService()
    {
        var recommendation = new GameRecommendation("Mystic Journey", 8, 2, 8);
        var service = new Mock<IRecommendationService>();
        service.Setup(item => item.RecommendAsync(It.IsAny<RecommendationRequest>()))
            .ReturnsAsync([recommendation]);
        var page = new RecommendationsByFiltersModel(service.Object)
        {
            GameName = "Mystic",
            MinimumScore = 7,
            MaximumScore = 9,
            Genre = "RPG",
            PageContext = PageTestHelper.CreateContext()
        };

        await page.OnGetAsync();

        Assert.Equal([recommendation], page.Recommendations);
        service.Verify(item => item.RecommendAsync(It.Is<RecommendationRequest>(request =>
            request.Mode == RecommendationMode.ByFilters
            && request.SearchTerm == "Mystic"
            && request.MinimumScore == 7
            && request.MaximumScore == 9
            && request.Genre == "RPG")), Times.Once);
    }

    [Fact]
    public async Task OnGetAsync_InvalidScoreRangeAddsModelErrorAndSkipsService()
    {
        var service = new Mock<IRecommendationService>();
        var page = new RecommendationsByFiltersModel(service.Object)
        {
            MinimumScore = 8,
            MaximumScore = 7,
            PageContext = PageTestHelper.CreateContext()
        };

        await page.OnGetAsync();

        Assert.False(page.ModelState.IsValid);
        Assert.Empty(page.Recommendations);
        service.Verify(item => item.RecommendAsync(It.IsAny<RecommendationRequest>()), Times.Never);
    }
}

public class RecommendationsByFriendsModelTests
{
    [Fact]
    public async Task OnGetAsync_WithoutFriendNameSkipsService()
    {
        var service = new Mock<IRecommendationService>();
        var page = new RecommendationsByFriendsModel(service.Object)
        {
            FriendName = "  ",
            PageContext = PageTestHelper.CreateContext()
        };

        await page.OnGetAsync();

        Assert.Empty(page.Recommendations);
        service.Verify(item => item.RecommendAsync(It.IsAny<RecommendationRequest>()), Times.Never);
    }

    [Fact]
    public async Task OnGetAsync_WithFriendNameRequestsFriendRecommendations()
    {
        var service = new Mock<IRecommendationService>();
        service.Setup(item => item.RecommendAsync(It.IsAny<RecommendationRequest>()))
            .ReturnsAsync([new GameRecommendation("Friend Game", 8, 1, 8)]);
        var page = new RecommendationsByFriendsModel(service.Object)
        {
            FriendName = "Alex",
            PageContext = PageTestHelper.CreateContext()
        };

        await page.OnGetAsync();

        Assert.Single(page.Recommendations);
        service.Verify(item => item.RecommendAsync(It.Is<RecommendationRequest>(request =>
            request.Mode == RecommendationMode.ByFriend
            && request.ReviewerName == "Alex")), Times.Once);
    }
}

public class RecommendationsByTasteModelTests
{
    [Fact]
    public async Task OnGetAsync_TrimsAndDeduplicatesFavoriteGames()
    {
        var service = new Mock<IRecommendationService>();
        service.Setup(item => item.RecommendAsync(It.IsAny<RecommendationRequest>()))
            .ReturnsAsync([new GameRecommendation("Similar Game", 8, 1, 8)]);
        var page = new RecommendationsByTasteModel(service.Object)
        {
            FavoriteGames = [" Favorite ", "favorite", "   ", "Another Game"],
            PageContext = PageTestHelper.CreateContext()
        };

        await page.OnGetAsync();

        Assert.Equal(["Favorite", "Another Game"], page.FavoriteGames);
        Assert.Single(page.Recommendations);
        service.Verify(item => item.RecommendAsync(It.Is<RecommendationRequest>(request =>
            request.Mode == RecommendationMode.ByTaste
            && request.FavoriteGames!.SequenceEqual(new[] { "Favorite", "Another Game" }))), Times.Once);
    }

    [Fact]
    public async Task OnGetAsync_MoreThanTenFavoritesAddsModelErrorAndSkipsService()
    {
        var service = new Mock<IRecommendationService>();
        var page = new RecommendationsByTasteModel(service.Object)
        {
            FavoriteGames = Enumerable.Range(1, 11).Select(index => $"Game {index}").ToList(),
            PageContext = PageTestHelper.CreateContext()
        };

        await page.OnGetAsync();

        Assert.False(page.ModelState.IsValid);
        Assert.Empty(page.Recommendations);
        service.Verify(item => item.RecommendAsync(It.IsAny<RecommendationRequest>()), Times.Never);
    }
}
