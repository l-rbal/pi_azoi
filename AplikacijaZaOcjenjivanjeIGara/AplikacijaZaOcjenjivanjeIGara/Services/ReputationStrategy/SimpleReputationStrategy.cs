using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public class SimpleReputationStrategy : IReputationStrategy
{
    public int Calculate(ReputationInput input) => input.Likes - input.Dislikes;
}
