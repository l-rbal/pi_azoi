using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Pages;

public class ReviewModel(
    IReviewRepository reviews,
    IRatingCalculationStrategy ratingStrategy,
    ITranslationService translationService) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Unesite naziv igre"), StringLength(100)]
    public string GameName { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Unesite ime recenzenta"), StringLength(100)]
    public string ReviewerName { get; set; } = "";

    [BindProperty, StringLength(100)]
    public string? Publisher { get; set; }

    [BindProperty, StringLength(100)]
    public string? Developer { get; set; }

    [BindProperty, StringLength(200)]
    public string? Genres { get; set; }

    [BindProperty, StringLength(100)]
    public string? Platform { get; set; }

    [BindProperty, StringLength(30)]
    public string? Difficulty { get; set; }

    [BindProperty, Range(typeof(decimal), "0", "1000", ErrorMessage = "Vrijeme mora biti između 0 i 1000 sati.")]
    public decimal? MainStoryHours { get; set; }

    [BindProperty, Range(typeof(decimal), "0", "1000", ErrorMessage = "Vrijeme mora biti između 0 i 1000 sati.")]
    public decimal? CompletionistHours { get; set; }

    [BindProperty, Range(1970, 2100, ErrorMessage = "Godina izdanja mora biti između 1970 i 2100.")]
    public int? ReleaseYear { get; set; }

    [BindProperty, Required(ErrorMessage = "Unesite ocjenu grafike"), Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10")]
    public int? Graphics { get; set; }

    [BindProperty, Required(ErrorMessage = "Unesite ocjenu igrivosti"), Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10")]
    public int? Gameplay { get; set; }

    [BindProperty, Required(ErrorMessage = "Unesite ocjenu zvuka"), Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10")]
    public int? Sound { get; set; }

    [BindProperty, Required(ErrorMessage = "Unesite ocjenu priče"), Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10")]
    public int? Story { get; set; }

    [BindProperty, StringLength(200)]
    public string? PcSpecs { get; set; }

    [BindProperty]
    public bool ReceivedForFree { get; set; }

    [BindProperty, Required(ErrorMessage = "Unesite tekst recenzije"), StringLength(5000)]
    public string Text { get; set; } = "";

    [TempData]
    public string? SuccessMessage { get; set; }

    public string? TranslatedPreview { get; private set; }
    public string? TranslationError { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var review = new ReviewBuilder(GameName, Text)
            .WithSegmentScores(Graphics!.Value, Gameplay!.Value, Sound!.Value, Story!.Value)
            .WithSystemSpecs(PcSpecs)
            .WithGameDetails(Publisher, Developer, Genres, Platform, Difficulty,
                MainStoryHours, CompletionistHours, ReleaseYear)
            .AsFreeCopy(ReceivedForFree)
            .Build();
        review.ReviewerName = ReviewerName.Trim();

        double overallScore = ratingStrategy.CalculateOverallScore(review);

        await reviews.AddAsync(review);

        SuccessMessage = $"Recenzija za \"{review.GameName}\" je objavljena (ukupna ocjena: {overallScore:0.0}).";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostTranslateAsync(string targetLang = "hr")
    {
        if (string.IsNullOrWhiteSpace(Text))
        {
            TranslationError = "Unesite tekst recenzije prije prevođenja.";
            return Page();
        }

        var result = await translationService.TranslateAsync(Text, targetLang);
        if (result.Success)
        {
            TranslatedPreview = result.TranslatedText;
            TranslationError = null;
        }
        else
        {
            TranslatedPreview = null;
            TranslationError = result.ErrorMessage ?? "Prijevod trenutno nije dostupan.";
        }

        return Page();
    }
}
