using System.ComponentModel.DataAnnotations;
using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AplikacijaZaOcjenjivanjeIGara.Pages;

public class RecommendationsByFriendsModel(IRecommendationService recommendationService) : PageModel
{
    [BindProperty(SupportsGet = true), StringLength(100)]
    public string? FriendName { get; set; }

    [BindProperty(SupportsGet = true), Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10.")]
    public int MinimumScore { get; set; } = 1;

    [BindProperty(SupportsGet = true), Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10.")]
    public int MaximumScore { get; set; } = 10;

    [BindProperty(SupportsGet = true), Range(1, 1000, ErrorMessage = "Broj recenzija mora biti između 1 i 1000.")]
    public int MinimumReviewCount { get; set; } = 1;

    public IReadOnlyList<GameRecommendation> Recommendations { get; private set; } = [];

    public async Task OnGetAsync()
    {
        if (MaximumScore < MinimumScore)
            ModelState.AddModelError(nameof(MaximumScore), "Maksimalna ocjena mora biti veća ili jednaka minimalnoj ocjeni.");
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(FriendName)) return;

        Recommendations = await recommendationService.RecommendAsync(new RecommendationRequest(
            RecommendationMode.ByFriend,
            MinimumScore: MinimumScore,
            MaximumScore: MaximumScore,
            MinimumReviewCount: MinimumReviewCount,
            ReviewerName: FriendName));
    }
}
