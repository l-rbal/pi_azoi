namespace AplikacijaZaOcjenjivanjeIGara.Models;

public record TranslationResult(bool Success, string? TranslatedText, string? DetectedLanguage, string? ErrorMessage)
{
    public static TranslationResult Ok(string translatedText, string? detectedLanguage = null) =>
        new(true, translatedText, detectedLanguage, null);

    public static TranslationResult Fail(string errorMessage) =>
        new(false, null, null, errorMessage);
}
