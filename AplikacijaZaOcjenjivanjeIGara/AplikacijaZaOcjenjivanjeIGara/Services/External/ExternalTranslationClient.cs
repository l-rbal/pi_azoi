namespace AplikacijaZaOcjenjivanjeIGara.Services.External;

// Simulacija vanjskog servisa/SDK-a čiji oblik odgovora ne odgovara izravno našoj aplikaciji
public record ExternalTranslationPayload(string OutputText, string SourceLang, int StatusCode);

public class ExternalTranslationClient
{
    public Task<ExternalTranslationPayload> RequestTranslationAsync(string rawInput, string langCode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            return Task.FromResult(new ExternalTranslationPayload("", "und", 400));

        // Jednostavna demonstracijska transformacija umjesto vanjskog HTTP poziva
        var translated = $"[{langCode.ToUpperInvariant()}] {rawInput}";
        return Task.FromResult(new ExternalTranslationPayload(translated, "auto", 200));
    }
}
