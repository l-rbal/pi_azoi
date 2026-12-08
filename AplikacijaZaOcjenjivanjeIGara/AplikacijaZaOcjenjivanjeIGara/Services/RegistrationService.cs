using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public class RegistrationService(
    IEnumerable<IRegistrationRule> rules,
    IUserRepository users,
    IPasswordService passwords) : IRegistrationService
{
    public async Task<OperationResult> RegisterAsync(RegisterRequest request)
    {
        // prođi kroz svako registracijsko pravilo
        var errors = new List<string>();
        foreach (var rule in rules)
        {
            var error = await rule.ValidateAsync(request);
            if (error is not null) errors.Add(error);
        }

        if (errors.Count > 0)
            return OperationResult.Fail(errors);

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant()
        };
        user.PasswordHash = passwords.Hash(user, request.Password);

        await users.AddAsync(user);
        return OperationResult.Ok();
    }
}