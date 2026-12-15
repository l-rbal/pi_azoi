using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public class ReputationCalculator(IReputationStrategy strategy)
{
    private IReputationStrategy _strategy = strategy;

    public void SetStrategy(IReputationStrategy strategy) => _strategy = strategy;

    public int Calculate(ReputationInput input) => _strategy.Calculate(input);
}
