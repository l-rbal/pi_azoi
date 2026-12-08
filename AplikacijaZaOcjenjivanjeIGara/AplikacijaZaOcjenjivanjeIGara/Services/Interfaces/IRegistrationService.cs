using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

public interface IRegistrationService
{
    Task<OperationResult> RegisterAsync(RegisterRequest request);
}