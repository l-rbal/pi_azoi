using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services.RegistrationRules;

public class UniqueEmailRule(IUserRepository users) : IRegistrationRule
{
    public async Task<string?> ValidateAsync(RegisterRequest request) =>
        await users.EmailExistsAsync(request.Email)
            ? "Račun s ovom e-poštom već postoji"
            : null;
}