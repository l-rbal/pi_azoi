using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

public interface IRegistrationRule
{
    /// <summary>Vraća error poruku ili null ako se pravilo dobro izvrši</summary>
    Task<string?> ValidateAsync(RegisterRequest request);
}