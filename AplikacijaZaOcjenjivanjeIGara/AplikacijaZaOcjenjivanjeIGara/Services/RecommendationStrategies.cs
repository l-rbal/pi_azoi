using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public sealed class FilterRecommendationStrategy : IRecommendationStrategy
{
    public RecommendationMode Mode => RecommendationMode.ByFilters;

    public IReadOnlyList<GameRecommendation> Recommend(
        IReadOnlyList<GameReview> reviews,
        RecommendationRequest request) =>
        RecommendationAggregation.FromReviews(reviews);
}

public sealed class TasteRecommendationStrategy : IRecommendationStrategy
{
    public RecommendationMode Mode => RecommendationMode.ByTaste;

    public IReadOnlyList<GameRecommendation> Recommend(
        IReadOnlyList<GameReview> reviews,
        RecommendationRequest request)
    {
        var favoriteNames = (request.FavoriteGames ?? [])
            .Append(request.FavoriteGame ?? "")
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (favoriteNames.Count == 0) return [];

        var recommendationDetails = RecommendationAggregation.FromReviews(reviews)
            .ToDictionary(game => game.GameName, StringComparer.OrdinalIgnoreCase);
        var games = reviews
            .GroupBy(review => review.GameName, StringComparer.OrdinalIgnoreCase)
            .Select(group =>
            {
                var gameName = group.OrderBy(review => review.GameName, StringComparer.Ordinal).First().GameName;
                return new GameProfile(
                    gameName,
                    group.Average(review => review.Graphics),
                    group.Average(review => review.Gameplay),
                    group.Average(review => review.Sound),
                    group.Average(review => review.Story),
                    group.Average(review => review.AverageScore),
                    group.Count(),
                    recommendationDetails[gameName]);
            })
            .ToList();

        var favorites = games
            .Where(game => favoriteNames.Contains(game.GameName, StringComparer.OrdinalIgnoreCase))
            .ToList();
        if (favorites.Count == 0) return [];

        var favoriteProfile = new GameProfile(
            string.Join(", ", favorites.Select(game => game.GameName)),
            favorites.Average(game => game.Graphics),
            favorites.Average(game => game.Gameplay),
            favorites.Average(game => game.Sound),
            favorites.Average(game => game.Story),
            favorites.Average(game => game.AverageScore),
            favorites.Sum(game => game.ReviewCount),
            favorites[0].Metadata);
        var matchedFavoriteNames = favorites.Select(game => game.GameName).ToHashSet(StringComparer.OrdinalIgnoreCase);

        return games
            .Where(game => !matchedFavoriteNames.Contains(game.GameName))
            .Select(game => new GameRecommendation(
                game.GameName,
                game.AverageScore,
                game.ReviewCount,
                Math.Max(0, 10 * (1 - Distance(favoriteProfile, game) / 18)), 
                game.Metadata.Publisher,
                game.Metadata.Developer,
                game.Metadata.Genres,
                game.Metadata.Platform,
                game.Metadata.Difficulty,
                game.Metadata.MainStoryHours,
                game.Metadata.CompletionistHours,
                game.Metadata.ReleaseYear))
            .OrderByDescending(game => game.RecommendationScore)
            .ThenByDescending(game => game.AverageScore)
            .ThenBy(game => game.GameName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static double Distance(GameProfile left, GameProfile right) => Math.Sqrt(
        Math.Pow(left.Graphics - right.Graphics, 2)
        + Math.Pow(left.Gameplay - right.Gameplay, 2)
        + Math.Pow(left.Sound - right.Sound, 2)
        + Math.Pow(left.Story - right.Story, 2));

    private sealed record GameProfile(
        string GameName,
        double Graphics,
        double Gameplay,
        double Sound,
        double Story,
        double AverageScore,
        int ReviewCount,
        GameRecommendation Metadata);
}

public sealed class FriendRecommendationStrategy : IRecommendationStrategy
{
    public RecommendationMode Mode => RecommendationMode.ByFriend;

    public IReadOnlyList<GameRecommendation> Recommend(
        IReadOnlyList<GameReview> reviews,
        RecommendationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ReviewerName)) return [];

        var friendReviews = reviews
            .Where(review => string.Equals(
                review.ReviewerName?.Trim(),
                request.ReviewerName.Trim(),
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        return RecommendationAggregation.FromReviews(friendReviews);
    }
}

internal static class RecommendationAggregation
{
    public static IReadOnlyList<GameRecommendation> FromReviews(IEnumerable<GameReview> reviews) =>
        reviews
            .GroupBy(review => review.GameName, StringComparer.OrdinalIgnoreCase)
            .Select(group =>
            {
                var groupReviews = group.ToList();
                var averageScore = groupReviews.Average(review => review.AverageScore);
                return CreateRecommendation(groupReviews, averageScore, averageScore);
            })
            .OrderByDescending(game => game.RecommendationScore)
            .ThenBy(game => game.GameName, StringComparer.OrdinalIgnoreCase)
            .ToList();

    public static GameRecommendation CreateRecommendation(
        IReadOnlyList<GameReview> reviews,
        double averageScore,
        double recommendationScore)
    {
        var representative = reviews
            .OrderByDescending(MetadataCount)
            .ThenByDescending(review => review.CreatedAt)
            .First();
        var genres = reviews
            .SelectMany(review => (review.Genres ?? "").Split([',', ';'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(genre => genre, StringComparer.OrdinalIgnoreCase);

        return new GameRecommendation(
            representative.GameName,
            averageScore,
            reviews.Count,
            recommendationScore,
            FirstValue(reviews.Select(review => review.Publisher)),
            FirstValue(reviews.Select(review => review.Developer)),
            string.Join(", ", genres),
            FirstValue(reviews.Select(review => review.Platform)),
            FirstValue(reviews.Select(review => review.Difficulty)),
            reviews.Select(review => review.MainStoryHours).FirstOrDefault(hours => hours is not null),
            reviews.Select(review => review.CompletionistHours).FirstOrDefault(hours => hours is not null),
            reviews.Select(review => review.ReleaseYear).FirstOrDefault(year => year is not null));
    }

    private static string? FirstValue(IEnumerable<string?> values) =>
        values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim();

    private static int MetadataCount(GameReview review) =>
        new object?[]
        {
            review.Publisher,
            review.Developer,
            review.Genres,
            review.Platform,
            review.Difficulty,
            review.MainStoryHours,
            review.CompletionistHours,
            review.ReleaseYear
        }.Count(value => value is not null && value is not string { Length: 0 });
}
