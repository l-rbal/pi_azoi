using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public class LoginService(IUserRepository users, IPasswordService passwords) : ILoginService
{
    public async Task<User?> ValidateCredentialsAsync(string email, string password)
    {
        var user = await users.GetByEmailAsync(email);
        if (user is null) return null;

        return passwords.Verify(user, password) ? user : null;
    }
}