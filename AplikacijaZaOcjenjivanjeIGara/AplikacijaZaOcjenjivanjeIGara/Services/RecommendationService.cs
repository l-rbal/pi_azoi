using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public sealed class RecommendationService(
    IReviewRepository reviews,
    IRecommendationStrategyFactory strategyFactory) : IRecommendationService
{
    public async Task<IReadOnlyList<GameRecommendation>> RecommendAsync(RecommendationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.MinimumScore is < 1 or > 10)
            throw new ArgumentOutOfRangeException(nameof(request), "Minimum score must be between 1 and 10.");
        if (request.MaximumScore is < 1 or > 10 || request.MaximumScore < request.MinimumScore)
            throw new ArgumentOutOfRangeException(nameof(request), "Maximum score must be between the minimum score and 10.");
        if (request.MinimumReviewCount < 1)
            throw new ArgumentOutOfRangeException(nameof(request), "Minimum review count must be at least 1.");
        if (request.MaximumMainStoryHours is < 0 or > 1000
            || request.MaximumCompletionistHours is < 0 or > 1000)
            throw new ArgumentOutOfRangeException(nameof(request), "Playtime limits must be between 0 and 1000 hours.");
        if (request.MinimumReleaseYear is < 1970 or > 2100
            || request.MaximumReleaseYear is < 1970 or > 2100
            || request.MinimumReleaseYear is not null && request.MaximumReleaseYear is not null
                && request.MinimumReleaseYear > request.MaximumReleaseYear)
            throw new ArgumentOutOfRangeException(nameof(request), "Release year filters must be between 1970 and 2100 and the minimum cannot exceed the maximum.");

        var reviewData = await reviews.GetAllAsync();
        var strategy = strategyFactory.Create(request.Mode);
        var filteredStrategy = new RecommendationFilterDecorator(strategy);
        return filteredStrategy.Recommend(reviewData, request);
    }
}
