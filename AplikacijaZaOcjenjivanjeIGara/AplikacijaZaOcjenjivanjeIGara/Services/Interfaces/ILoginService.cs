using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

public interface ILoginService
{
    /// <summary>Vraća korisnika ako su podatci validni, inače vrati null</summary>
    Task<User?> ValidateCredentialsAsync(string email, string password);
}