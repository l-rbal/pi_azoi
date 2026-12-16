using System.ComponentModel.DataAnnotations;
using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AplikacijaZaOcjenjivanjeIGara.Pages;

public class RecommendationsByFiltersModel(IRecommendationService recommendationService) : PageModel
{
    [BindProperty(SupportsGet = true), StringLength(100)]
    public string? GameName { get; set; }

    [BindProperty(SupportsGet = true), Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10.")]
    public int MinimumScore { get; set; } = 1;

    [BindProperty(SupportsGet = true), Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10.")]
    public int MaximumScore { get; set; } = 10;

    [BindProperty(SupportsGet = true), Range(1, 1000, ErrorMessage = "Broj recenzija mora biti između 1 i 1000.")]
    public int MinimumReviewCount { get; set; } = 1;

    [BindProperty(SupportsGet = true), StringLength(100)]
    public string? Publisher { get; set; }

    [BindProperty(SupportsGet = true), StringLength(100)]
    public string? Developer { get; set; }

    [BindProperty(SupportsGet = true), StringLength(100)]
    public string? Genre { get; set; }

    [BindProperty(SupportsGet = true), StringLength(100)]
    public string? Platform { get; set; }

    [BindProperty(SupportsGet = true), StringLength(30)]
    public string? Difficulty { get; set; }

    [BindProperty(SupportsGet = true), Range(typeof(decimal), "0", "1000", ErrorMessage = "Vrijeme mora biti između 0 i 1000 sati.")]
    public decimal? MaximumMainStoryHours { get; set; }

    [BindProperty(SupportsGet = true), Range(typeof(decimal), "0", "1000", ErrorMessage = "Vrijeme mora biti između 0 i 1000 sati.")]
    public decimal? MaximumCompletionistHours { get; set; }

    [BindProperty(SupportsGet = true), Range(1970, 2100, ErrorMessage = "Godina mora biti između 1970 i 2100.")]
    public int? MinimumReleaseYear { get; set; }

    [BindProperty(SupportsGet = true), Range(1970, 2100, ErrorMessage = "Godina mora biti između 1970 i 2100.")]
    public int? MaximumReleaseYear { get; set; }

    public IReadOnlyList<GameRecommendation> Recommendations { get; private set; } = []; 

    public async Task OnGetAsync()
    {
        if (MaximumScore < MinimumScore)
            ModelState.AddModelError(nameof(MaximumScore), "Maksimalna ocjena mora biti veća ili jednaka minimalnoj ocjeni.");
        if (MinimumReleaseYear is not null && MaximumReleaseYear is not null
            && MinimumReleaseYear > MaximumReleaseYear)
            ModelState.AddModelError(nameof(MaximumReleaseYear), "Završna godina mora biti veća ili jednaka početnoj godini.");
        if (!ModelState.IsValid) return;

        Recommendations = await recommendationService.RecommendAsync(new RecommendationRequest(
            RecommendationMode.ByFilters,
            SearchTerm: GameName,
            MinimumScore: MinimumScore,
            MaximumScore: MaximumScore,
            MinimumReviewCount: MinimumReviewCount,
            Publisher: Publisher,
            Developer: Developer,
            Genre: Genre,
            Platform: Platform,
            Difficulty: Difficulty,
            MaximumMainStoryHours: MaximumMainStoryHours,
            MaximumCompletionistHours: MaximumCompletionistHours,
            MinimumReleaseYear: MinimumReleaseYear,
            MaximumReleaseYear: MaximumReleaseYear));
    }
}
