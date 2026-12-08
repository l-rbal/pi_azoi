using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services.RegistrationRules;

public class PasswordMatchRule : IRegistrationRule
{
    public Task<string?> ValidateAsync(RegisterRequest request) =>
        Task.FromResult(request.Password == request.ConfirmPassword
            ? null
            : "Lozinke se ne podudaraju");
}