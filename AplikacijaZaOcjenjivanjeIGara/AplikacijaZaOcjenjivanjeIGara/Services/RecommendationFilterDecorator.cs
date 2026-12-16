using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public sealed class RecommendationFilterDecorator(IRecommendationStrategy inner) : IRecommendationStrategy
{
    public RecommendationMode Mode => inner.Mode;

    public IReadOnlyList<GameRecommendation> Recommend(
        IReadOnlyList<GameReview> reviews,
        RecommendationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var results = inner.Recommend(reviews, request);
        var searchTerm = request.SearchTerm?.Trim();

        return results
            .Where(game => game.AverageScore >= request.MinimumScore)
            .Where(game => game.AverageScore <= request.MaximumScore)
            .Where(game => game.ReviewCount >= request.MinimumReviewCount)
            .Where(game => Matches(game.GameName, searchTerm))
            .Where(game => Matches(game.Publisher, request.Publisher))
            .Where(game => Matches(game.Developer, request.Developer))
            .Where(game => MatchesAnyGenre(game.Genres, request.Genre))
            .Where(game => Matches(game.Platform, request.Platform))
            .Where(game => Matches(game.Difficulty, request.Difficulty))
            .Where(game => request.MaximumMainStoryHours is null
                || game.MainStoryHours is not null && game.MainStoryHours <= request.MaximumMainStoryHours)
            .Where(game => request.MaximumCompletionistHours is null
                || game.CompletionistHours is not null && game.CompletionistHours <= request.MaximumCompletionistHours)
            .Where(game => request.MinimumReleaseYear is null
                || game.ReleaseYear is not null && game.ReleaseYear >= request.MinimumReleaseYear)
            .Where(game => request.MaximumReleaseYear is null
                || game.ReleaseYear is not null && game.ReleaseYear <= request.MaximumReleaseYear)
            .Take(Math.Clamp(request.MaximumResults, 1, 50))
            .ToList();
    }

    private static bool Matches(string? value, string? filter) =>
        string.IsNullOrWhiteSpace(filter)
        || value?.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase) == true;

    private static bool MatchesAnyGenre(string? genres, string? filter) =>
        string.IsNullOrWhiteSpace(filter)
        || genres?.Split([',', ';'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Any(genre => genre.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase)) == true;
}
