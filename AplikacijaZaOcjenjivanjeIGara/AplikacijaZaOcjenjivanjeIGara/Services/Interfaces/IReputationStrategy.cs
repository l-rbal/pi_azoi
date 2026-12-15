using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

public interface IReputationStrategy
{
    int Calculate(ReputationInput input);
}
