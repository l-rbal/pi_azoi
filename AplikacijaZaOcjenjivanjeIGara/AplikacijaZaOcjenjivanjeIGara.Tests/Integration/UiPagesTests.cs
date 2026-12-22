using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Integration;

// TESTOVI UI KOMPONENTI: aplikacija renderira pravu stranicu, a mi u HTML-u provjeravamo
// da su prisutni elementi koje korisnik vidi (naslovi, gumbi, polja forme, linkovi).
public class UiPagesTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task HomePage_ShowsTitleAndFourNavigationButtons()
    {
        var response = await factory.CreateTestClient().GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.GetDocumentAsync();
        Assert.Equal("Gamerate", page.QuerySelector("h1")!.TextContent.Trim());

        var buttons = page.QuerySelectorAll("button").Select(b => b.TextContent.Trim()).ToList();
        Assert.Equal(["Registracija", "Recenzija", "Preporuke igara", "Indeks igara"], buttons);
    }

    [Fact]
    public async Task HomePage_RegisterButtonLinksToRegisterPage()
    {
        var page = await (await factory.CreateTestClient().GetAsync("/")).GetDocumentAsync();

        var link = page.QuerySelectorAll("a").First(a => a.TextContent.Contains("Registracija"));
        Assert.Equal("/Register", link.GetAttribute("href"));
    }

    [Fact]
    public async Task HomePage_LoadsStylesheet()
    {
        var page = await (await factory.CreateTestClient().GetAsync("/")).GetDocumentAsync();

        var css = page.QuerySelector("link[rel='stylesheet']")!.GetAttribute("href");
        Assert.StartsWith("/css/site", css);
        Assert.EndsWith(".css", css?.Split('?')[0]);
    }

    [Fact]
    public async Task RegisterPage_HasAllFormFieldsWithCorrectTypes()
    {
        var response = await factory.CreateTestClient().GetAsync("/Register");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.GetDocumentAsync();
        Assert.Equal("Registracija", page.QuerySelector("h2")!.TextContent.Trim());
        Assert.Equal("text", page.QuerySelector("input[name='FullName']")!.GetAttribute("type"));
        Assert.Equal("email", page.QuerySelector("input[name='Email']")!.GetAttribute("type"));
        Assert.Equal("password", page.QuerySelector("input[name='Password']")!.GetAttribute("type"));
        Assert.Equal("password", page.QuerySelector("input[name='ConfirmPassword']")!.GetAttribute("type"));
        Assert.NotNull(page.QuerySelector("button[type='submit']"));
        Assert.NotNull(page.QuerySelector("input[name='__RequestVerificationToken']"));
    }

    [Fact]
    public async Task ErrorPage_Renders()
    {
        var response = await factory.CreateTestClient().GetAsync("/Error");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task StylesheetFile_IsServed()
    {
        var response = await factory.CreateTestClient().GetAsync("/css/site.css");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(".register-container", await response.Content.ReadAsStringAsync());
    }
}
