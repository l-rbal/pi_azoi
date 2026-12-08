using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services.RegistrationRules;

public class CollegeEmailRule : IRegistrationRule
{
    private static readonly string[] AllowedDomains = ["algebra.hr"];

    public Task<string?> ValidateAsync(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var ok = AllowedDomains.Any(d => email.EndsWith("@" + d));

        return Task.FromResult(ok
            ? null
            : "Registracija je dopuštena samo s fakultetskom e-poštom");
    }
}