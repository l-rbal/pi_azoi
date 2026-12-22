using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Services;

// PasswordService nema ovisnosti o drugim slojevima (samo omata ASP.NET PasswordHasher),
// pa nema što mockati – testira se izravno.
public class PasswordServiceTests
{
    private readonly PasswordService _service = new();
    private readonly User _user = new() { Email = "ana@algebra.hr" };

    [Fact]
    public void Hash_DoesNotReturnPlainPassword()
    {
        var hash = _service.Hash(_user, "lozinka123");

        Assert.False(string.IsNullOrWhiteSpace(hash));
        Assert.NotEqual("lozinka123", hash);
    }

    [Fact]
    public void Verify_CorrectPassword_ReturnsTrue()
    {
        _user.PasswordHash = _service.Hash(_user, "lozinka123");

        Assert.True(_service.Verify(_user, "lozinka123"));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        _user.PasswordHash = _service.Hash(_user, "lozinka123");

        Assert.False(_service.Verify(_user, "kriva123"));
    }
}
