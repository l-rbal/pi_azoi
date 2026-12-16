using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.External;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public class TranslationServiceAdapter(ExternalTranslationClient externalClient) : ITranslationService
{
    public async Task<TranslationResult> TranslateAsync(string text, string targetLanguage, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
            return TranslationResult.Fail("Tekst za prijevod ne može biti prazan.");

        try
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(2));

            var response = await externalClient.RequestTranslationAsync(text, targetLanguage, timeoutCts.Token);
            if (response.StatusCode != 200 || string.IsNullOrWhiteSpace(response.OutputText))
                return TranslationResult.Fail("Prijevod trenutno nije dostupan.");

            return TranslationResult.Ok(response.OutputText, response.SourceLang);
        }
        catch (OperationCanceledException)
        {
            return TranslationResult.Fail("Prijevod trenutno nije dostupan.");
        }
        catch (Exception)
        {
            return TranslationResult.Fail("Prijevod trenutno nije dostupan.");
        }
    }
}
