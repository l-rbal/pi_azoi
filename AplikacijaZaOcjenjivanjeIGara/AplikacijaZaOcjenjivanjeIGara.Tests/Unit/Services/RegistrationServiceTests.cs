using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using Moq;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Services;

// UNIT TEST: RegistrationService se testira u potpunoj izolaciji.
// Sve njegove ovisnosti (repozitorij, servis za lozinke, pravila) zamijenjene su mockovima,
// tako da test provjerava SAMO logiku registracije, a ne bazu, hashiranje ili pravila.
public class RegistrationServiceTests
{
    // Mock repozitorija: ne sprema ništa stvarno, ali bilježi je li AddAsync pozvan i s čime.
    private readonly Mock<IUserRepository> _repo = new();

    // Mock servisa za lozinke: pravo hashiranje je sporo i nepredvidivo (sol),
    // pa mu kažemo da uvijek vrati "HASH" kako bismo mogli provjeriti rezultat.
    private readonly Mock<IPasswordService> _passwords = new();

    private static RegisterRequest ValidRequest() =>
        new("Ana Anić", "  Ana@Algebra.hr ", "lozinka123", "lozinka123");

    // Pomoćna metoda: stvara lažno pravilo koje vraća zadanu grešku (ili null = prolazi).
    private static Mock<IRegistrationRule> Rule(string? error)
    {
        var rule = new Mock<IRegistrationRule>();
        rule.Setup(r => r.ValidateAsync(It.IsAny<RegisterRequest>())).ReturnsAsync(error);
        return rule;
    }

    private RegistrationService CreateService(params Mock<IRegistrationRule>[] rules) =>
        new(rules.Select(r => r.Object), _repo.Object, _passwords.Object);

    [Fact]
    public async Task RegisterAsync_AllRulesPass_SavesUserWithHashedPassword()
    {
        // Arrange – pripremamo mockove: hash uvijek vraća "HASH", oba pravila prolaze
        _passwords.Setup(p => p.Hash(It.IsAny<User>(), "lozinka123")).Returns("HASH");
        var service = CreateService(Rule(null), Rule(null));

        // Act – pozivamo metodu koju testiramo
        var result = await service.RegisterAsync(ValidRequest());

        // Assert – registracija je uspjela i nema grešaka
        Assert.True(result.Success);
        Assert.Empty(result.Errors);

        // Assert – repozitoriju je točno jednom predan korisnik s očišćenim e-mailom
        // (mala slova, bez razmaka), imenom bez razmaka i hashiranom lozinkom
        _repo.Verify(r => r.AddAsync(It.Is<User>(u =>
            u.Email == "ana@algebra.hr" &&
            u.FullName == "Ana Anić" &&
            u.PasswordHash == "HASH")), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_SomeRulesFail_ReturnsAllErrorsAndDoesNotSave()
    {
        var service = CreateService(Rule("Greška 1"), Rule(null), Rule("Greška 2"));

        var result = await service.RegisterAsync(ValidRequest());

        Assert.False(result.Success);
        Assert.Equal(["Greška 1", "Greška 2"], result.Errors);
        // Kad pravila padnu, korisnik se ne smije ni hashirati ni spremiti
        _passwords.Verify(p => p.Hash(It.IsAny<User>(), It.IsAny<string>()), Times.Never);
        _repo.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_NoRules_Succeeds()
    {
        _passwords.Setup(p => p.Hash(It.IsAny<User>(), It.IsAny<string>())).Returns("HASH");
        var service = CreateService();

        var result = await service.RegisterAsync(ValidRequest());

        Assert.True(result.Success);
        _repo.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
    }
}
