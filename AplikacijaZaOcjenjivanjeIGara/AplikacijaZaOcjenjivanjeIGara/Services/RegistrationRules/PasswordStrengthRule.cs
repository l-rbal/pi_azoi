using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services.RegistrationRules;

public class PasswordStrengthRule : IRegistrationRule
{
    public Task<string?> ValidateAsync(RegisterRequest request)
    {
        var p = request.Password ?? "";
        var ok = p.Length >= 8 && p.Any(char.IsDigit) && p.Any(char.IsLetter);

        return Task.FromResult(ok
            ? null
            : "Lozinka mora imati barem 8 znakova, slovo i broj");
    }
}