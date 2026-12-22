using AngleSharp;
using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Integration;

internal static class TestHelpers
{
    // Klijent koji ne prati preusmjeravanja (da možemo provjeriti 302) i čuva kolačiće (antiforgery)
    public static HttpClient CreateTestClient(this WebApplicationFactory<Program> factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost")
        });

    // Pretvara HTML odgovor u DOM, tako da možemo tražiti elemente kao u pregledniku
    public static async Task<IDocument> GetDocumentAsync(this HttpResponseMessage response)
    {
        var html = await response.Content.ReadAsStringAsync();
        var context = BrowsingContext.New(Configuration.Default);
        return await context.OpenAsync(req => req.Content(html));
    }

    // Razor forme imaju skriveni antiforgery token; bez njega POST vraća 400
    public static async Task<string> GetAntiforgeryTokenAsync(this HttpClient client, string url)
    {
        var page = await (await client.GetAsync(url)).GetDocumentAsync();
        return page.QuerySelector("input[name='__RequestVerificationToken']")!.GetAttribute("value")!;
    }
}
