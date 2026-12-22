using AplikacijaZaOcjenjivanjeIGara.Services;
using AplikacijaZaOcjenjivanjeIGara.Services.External;
using Moq;
using Xunit;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit;

public class TranslationServiceAdapterTests
{
    [Fact]
    public async Task TranslateAsync_EmptyText_ReturnsFailureWithoutCallingClient()
    {
        var mockClient = new Mock<ExternalTranslationClient>(MockBehavior.Strict);
        var adapter = new TranslationServiceAdapter(mockClient.Object);

        var result = await adapter.TranslateAsync("   ", "hr");

        Assert.False(result.Success);
        Assert.NotNull(result.ErrorMessage);
        mockClient.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task TranslateAsync_ValidText_ReturnsTranslatedResult()
    {
        var client = new ExternalTranslationClient();
        var adapter = new TranslationServiceAdapter(client);

        var result = await adapter.TranslateAsync("Great game", "hr");

        Assert.True(result.Success);
        Assert.Equal("[HR] Great game", result.TranslatedText);
        Assert.Null(result.ErrorMessage);
    }
}
