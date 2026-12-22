using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Integration;

public class ReviewRazorPageHttpTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Get_ReviewPage_ReturnsSuccessAndHtml()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/Review");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Recenzija igre", html);
    }
}
