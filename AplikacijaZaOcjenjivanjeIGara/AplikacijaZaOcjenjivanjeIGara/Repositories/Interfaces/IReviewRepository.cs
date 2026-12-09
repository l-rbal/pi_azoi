using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;

public interface IReviewRepository
{
    Task AddAsync(GameReview review);
    Task<IReadOnlyList<GameReview>> GetAllAsync();
}
