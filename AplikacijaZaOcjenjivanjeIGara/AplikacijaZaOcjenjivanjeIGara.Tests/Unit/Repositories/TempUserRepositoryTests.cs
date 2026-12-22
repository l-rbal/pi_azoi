using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Repositories;

public class TempUserRepositoryTests
{
    private readonly TempUserRepository _repo = new();

    [Fact]
    public async Task GetByEmail_Missing_ReturnsNull()
    {
        Assert.Null(await _repo.GetByEmailAsync("nema@algebra.hr"));
    }

    [Fact]
    public async Task Add_ThenGetByEmail_IgnoresCaseAndSpaces()
    {
        var user = new User { Email = "Ana@Algebra.hr" };
        await _repo.AddAsync(user);

        var found = await _repo.GetByEmailAsync("  ana@ALGEBRA.hr ");

        Assert.Same(user, found);
    }

    [Fact]
    public async Task EmailExists_ReflectsAddedUsers()
    {
        Assert.False(await _repo.EmailExistsAsync("ana@algebra.hr"));

        await _repo.AddAsync(new User { Email = "ana@algebra.hr" });

        Assert.True(await _repo.EmailExistsAsync("ANA@algebra.hr"));
    }
}
