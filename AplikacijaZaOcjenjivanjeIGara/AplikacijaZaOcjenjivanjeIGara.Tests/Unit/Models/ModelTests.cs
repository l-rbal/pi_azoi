using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Models;

public class OperationResultTests
{
    [Fact]
    public void Ok_IsSuccessWithoutErrors()
    {
        var result = OperationResult.Ok();

        Assert.True(result.Success);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Fail_ContainsErrors()
    {
        var result = OperationResult.Fail(["a", "b"]);

        Assert.False(result.Success);
        Assert.Equal(["a", "b"], result.Errors);
    }
}

public class UserTests
{
    [Fact]
    public void NewUser_HasDefaults()
    {
        var before = DateTime.UtcNow;
        var user = new User();

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal(UserRole.Student, user.Role);
        Assert.Equal("", user.FullName);
        Assert.Equal("", user.Email);
        Assert.Equal("", user.PasswordHash);
        Assert.InRange(user.CreatedAt, before, DateTime.UtcNow);
    }

    [Fact]
    public void TwoUsers_HaveDifferentIds()
    {
        Assert.NotEqual(new User().Id, new User().Id);
    }
}
