using System.Collections.Concurrent;
using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Repositories;

// Za testiranje bez baze podataka
public class TempReviewRepository : IReviewRepository
{
    private readonly ConcurrentDictionary<Guid, GameReview> _reviews = new();

    public Task AddAsync(GameReview review)
    {
        _reviews[review.Id] = review;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<GameReview>> GetAllAsync() =>
        Task.FromResult<IReadOnlyList<GameReview>>(
            _reviews.Values.OrderByDescending(r => r.CreatedAt).ToList());
}
