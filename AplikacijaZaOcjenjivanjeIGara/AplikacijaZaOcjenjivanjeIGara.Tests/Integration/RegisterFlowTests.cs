using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Integration;

// INTEGRACIJSKI TEST: ništa nije mockano.
// WebApplicationFactory pokreće CIJELU aplikaciju u memoriji (Program.cs, DI, prave servise,
// pravi InMemoryUserRepository, pravi PasswordService i sva pravila) i šalje joj prave HTTP zahtjeve.
// Testira se da svi slojevi zajedno rade: forma → RegisterModel → RegistrationService → pravila → repozitorij.
public class RegisterFlowTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    // Svaki test koristi jedinstveni e-mail jer svi testovi u klasi dijele istu aplikaciju (Singleton repozitorij)
    private static string UniqueEmail() => $"student{Guid.NewGuid():N}@algebra.hr";

    private static async Task<HttpResponseMessage> PostRegisterAsync(
        HttpClient client, string email, string password, string confirm)
    {
        // 1) Dohvati stranicu da dobiješ antiforgery token i kolačić (kao pravi preglednik)
        var token = await client.GetAntiforgeryTokenAsync("/Register");

        // 2) Pošalji formu s istim imenima polja kakva generira asp-for
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["FullName"] = "Ana Anić",
            ["Email"] = email,
            ["Password"] = password,
            ["ConfirmPassword"] = confirm,
            ["__RequestVerificationToken"] = token
        });
        return await client.PostAsync("/Register", form);
    }

    [Fact]
    public async Task ValidRegistration_RedirectsToHomePage()
    {
        // Arrange – klijent koji razgovara s pravom aplikacijom
        var client = factory.CreateTestClient();

        // Act – registracija s ispravnim podacima
        var response = await PostRegisterAsync(client, UniqueEmail(), "lozinka123", "lozinka123");

        // Assert – aplikacija preusmjerava (302) na početnu stranicu "/"
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/", response.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task NonFacultyEmail_ShowsErrorOnPage()
    {
        var client = factory.CreateTestClient();

        var response = await PostRegisterAsync(client, "ana@gmail.com", "lozinka123", "lozinka123");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.GetDocumentAsync();
        Assert.Contains("Registracija je dopuštena samo s fakultetskom e-poštom", page.Body!.TextContent);
    }

    [Fact]
    public async Task SameEmailTwice_SecondAttemptShowsDuplicateError()
    {
        var client = factory.CreateTestClient();
        var email = UniqueEmail();

        var first = await PostRegisterAsync(client, email, "lozinka123", "lozinka123");
        var second = await PostRegisterAsync(client, email, "lozinka123", "lozinka123");

        // Prvi put uspjeh, drugi put pravi UniqueEmailRule nađe korisnika u pravom repozitoriju
        Assert.Equal(HttpStatusCode.Redirect, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var page = await second.GetDocumentAsync();
        Assert.Contains("Račun s ovom e-poštom već postoji", page.Body!.TextContent);
    }

    [Fact]
    public async Task WeakAndMismatchedPassword_ShowsBothErrors()
    {
        var client = factory.CreateTestClient();

        var response = await PostRegisterAsync(client, UniqueEmail(), "abc", "xyz");

        var text = (await response.GetDocumentAsync()).Body!.TextContent;
        Assert.Contains("Lozinke se ne podudaraju", text);
        Assert.Contains("Lozinka mora imati barem 8 znakova, slovo i broj", text);
    }

    [Fact]
    public async Task MissingFields_ShowsValidationErrors()
    {
        var client = factory.CreateTestClient();
        var token = await client.GetAntiforgeryTokenAsync("/Register");

        var response = await client.PostAsync("/Register", new FormUrlEncodedContent(
            new Dictionary<string, string> { ["__RequestVerificationToken"] = token }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var text = (await response.GetDocumentAsync()).Body!.TextContent;
        Assert.Contains("Unesite ime i prezime", text);
    }
}
