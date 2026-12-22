using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services.RegistrationRules;
using Moq;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Rules;

public class CollegeEmailRuleTests
{
    [Theory]
    [InlineData("ana@algebra.hr")]
    [InlineData("  ANA@Algebra.HR  ")]
    public async Task FacultyEmail_Passes(string email)
    {
        var error = await new CollegeEmailRule().ValidateAsync(new RegisterRequest("Ana", email, "x", "x"));

        Assert.Null(error);
    }

    [Theory]
    [InlineData("ana@gmail.com")]
    [InlineData("ana@algebra.hr.com")]
    [InlineData("ana@notalgebra.hr")]
    public async Task OtherEmail_Fails(string email)
    {
        var error = await new CollegeEmailRule().ValidateAsync(new RegisterRequest("Ana", email, "x", "x"));

        Assert.Equal("Registracija je dopuštena samo s fakultetskom e-poštom", error);
    }
}

public class PasswordMatchRuleTests
{
    [Fact]
    public async Task SamePasswords_Pass()
    {
        var error = await new PasswordMatchRule().ValidateAsync(new RegisterRequest("Ana", "a@algebra.hr", "abc12345", "abc12345"));

        Assert.Null(error);
    }

    [Fact]
    public async Task DifferentPasswords_Fail()
    {
        var error = await new PasswordMatchRule().ValidateAsync(new RegisterRequest("Ana", "a@algebra.hr", "abc12345", "abc99999"));

        Assert.Equal("Lozinke se ne podudaraju", error);
    }
}

public class PasswordStrengthRuleTests
{
    [Theory]
    [InlineData("lozinka123")]
    [InlineData("a1b2c3d4")]
    public async Task StrongPassword_Passes(string password)
    {
        var error = await new PasswordStrengthRule().ValidateAsync(new RegisterRequest("Ana", "a@algebra.hr", password, password));

        Assert.Null(error);
    }

    [Theory]
    [InlineData("abc1")]          // prekratka
    [InlineData("samoslova")]     // nema broja
    [InlineData("12345678")]      // nema slova
    [InlineData("")]              // prazna
    public async Task WeakPassword_Fails(string password)
    {
        var error = await new PasswordStrengthRule().ValidateAsync(new RegisterRequest("Ana", "a@algebra.hr", password, password));

        Assert.Equal("Lozinka mora imati barem 8 znakova, slovo i broj", error);
    }

    [Fact]
    public async Task NullPassword_Fails()
    {
        var error = await new PasswordStrengthRule().ValidateAsync(new RegisterRequest("Ana", "a@algebra.hr", null!, null!));

        Assert.NotNull(error);
    }
}

public class UniqueEmailRuleTests
{
    // Repozitorij je mockan: pravilo samo pita "postoji li e-mail?" i ne zanima ga gdje su podaci
    private readonly Mock<IUserRepository> _repo = new();

    [Fact]
    public async Task NewEmail_Passes()
    {
        _repo.Setup(r => r.EmailExistsAsync("nova@algebra.hr")).ReturnsAsync(false);

        var error = await new UniqueEmailRule(_repo.Object).ValidateAsync(new RegisterRequest("Ana", "nova@algebra.hr", "x", "x"));

        Assert.Null(error);
    }

    [Fact]
    public async Task ExistingEmail_Fails()
    {
        _repo.Setup(r => r.EmailExistsAsync("ana@algebra.hr")).ReturnsAsync(true);

        var error = await new UniqueEmailRule(_repo.Object).ValidateAsync(new RegisterRequest("Ana", "ana@algebra.hr", "x", "x"));

        Assert.Equal("Račun s ovom e-poštom već postoji", error);
    }
}
