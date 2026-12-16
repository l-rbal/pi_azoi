using System.ComponentModel.DataAnnotations;
using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AplikacijaZaOcjenjivanjeIGara.Pages;

public class RecommendationsByTasteModel(IRecommendationService recommendationService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public List<string> FavoriteGames { get; set; } = [];

    [BindProperty(SupportsGet = true), Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10.")]
    public int MinimumScore { get; set; } = 1;

    [BindProperty(SupportsGet = true), Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10.")]
    public int MaximumScore { get; set; } = 10;

    [BindProperty(SupportsGet = true), Range(1, 1000, ErrorMessage = "Broj recenzija mora biti između 1 i 1000.")]
    public int MinimumReviewCount { get; set; } = 1;

    public IReadOnlyList<GameRecommendation> Recommendations { get; private set; } = [];

    public async Task OnGetAsync()
    {
        FavoriteGames = FavoriteGames
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (FavoriteGames.Count > 10)
            ModelState.AddModelError(nameof(FavoriteGames), "Možete dodati najviše 10 omiljenih igara.");
        if (FavoriteGames.Any(name => name.Length > 100))
            ModelState.AddModelError(nameof(FavoriteGames), "Naziv igre ne može biti dulji od 100 znakova.");
        if (MaximumScore < MinimumScore)
            ModelState.AddModelError(nameof(MaximumScore), "Maksimalna ocjena mora biti veća ili jednaka minimalnoj ocjeni.");
        if (!ModelState.IsValid) return;

        Recommendations = await recommendationService.RecommendAsync(new RecommendationRequest(
            RecommendationMode.ByTaste,
            MinimumScore: MinimumScore,
            MaximumScore: MaximumScore,
            MinimumReviewCount: MinimumReviewCount,
            FavoriteGames: FavoriteGames));
    }
}
