namespace AplikacijaZaOcjenjivanjeIGara.Models;

public enum RecommendationMode
{
    ByFilters,
    ByTaste,
    ByFriend
}

public sealed record RecommendationRequest(
    RecommendationMode Mode,
    string? SearchTerm = null,
    int MinimumScore = 1,
    int MaximumScore = 10,
    int MinimumReviewCount = 1,
    string? Publisher = null,
    string? Developer = null,
    string? Genre = null,
    string? Platform = null,
    string? Difficulty = null,
    decimal? MaximumMainStoryHours = null,
    decimal? MaximumCompletionistHours = null,
    int? MinimumReleaseYear = null,
    int? MaximumReleaseYear = null,
    string? FavoriteGame = null,
    IReadOnlyList<string>? FavoriteGames = null,
    string? ReviewerName = null,
    int MaximumResults = 10);

public sealed record GameRecommendation(
    string GameName,
    double AverageScore,
    int ReviewCount,
    double RecommendationScore,
    string? Publisher = null,
    string? Developer = null,
    string? Genres = null,
    string? Platform = null,
    string? Difficulty = null,
    decimal? MainStoryHours = null,
    decimal? CompletionistHours = null,
    int? ReleaseYear = null);
