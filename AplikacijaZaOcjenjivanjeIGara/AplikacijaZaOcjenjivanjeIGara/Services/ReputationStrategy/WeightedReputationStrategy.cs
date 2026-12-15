using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public class WeightedReputationStrategy : IReputationStrategy
{
    public int Calculate(ReputationInput input) =>
        input.ReviewCount * 5 + input.Likes * 2 - input.Dislikes * 3;
}
