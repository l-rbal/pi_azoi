using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using Moq;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Services;

public class LoginServiceTests
{
    private readonly Mock<IUserRepository> _repo = new();
    private readonly Mock<IPasswordService> _passwords = new();
    private readonly User _user = new() { Email = "ana@algebra.hr", PasswordHash = "HASH" };

    private LoginService CreateService() => new(_repo.Object, _passwords.Object);

    [Fact]
    public async Task ValidateCredentials_UserNotFound_ReturnsNullWithoutCheckingPassword()
    {
        _repo.Setup(r => r.GetByEmailAsync("nema@algebra.hr")).ReturnsAsync((User?)null);

        var result = await CreateService().ValidateCredentialsAsync("nema@algebra.hr", "x");

        Assert.Null(result);
        _passwords.Verify(p => p.Verify(It.IsAny<User>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ValidateCredentials_WrongPassword_ReturnsNull()
    {
        _repo.Setup(r => r.GetByEmailAsync(_user.Email)).ReturnsAsync(_user);
        _passwords.Setup(p => p.Verify(_user, "kriva")).Returns(false);

        var result = await CreateService().ValidateCredentialsAsync(_user.Email, "kriva");

        Assert.Null(result);
    }

    [Fact]
    public async Task ValidateCredentials_CorrectPassword_ReturnsUser()
    {
        _repo.Setup(r => r.GetByEmailAsync(_user.Email)).ReturnsAsync(_user);
        _passwords.Setup(p => p.Verify(_user, "tocna123")).Returns(true);

        var result = await CreateService().ValidateCredentialsAsync(_user.Email, "tocna123");

        Assert.Same(_user, result);
    }
}
