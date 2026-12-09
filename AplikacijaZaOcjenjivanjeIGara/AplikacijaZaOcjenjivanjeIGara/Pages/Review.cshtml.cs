using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Pages;

public class ReviewModel(IReviewRepository reviews) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Unesite naziv igre"), StringLength(100)]
    public string GameName { get; set; } = "";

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

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        await reviews.AddAsync(new GameReview
        {
            GameName = GameName.Trim(),
            Graphics = Graphics!.Value,
            Gameplay = Gameplay!.Value,
            Sound = Sound!.Value,
            Story = Story!.Value,
            PcSpecs = PcSpecs?.Trim(),
            ReceivedForFree = ReceivedForFree,
            Text = Text.Trim()
        });

        SuccessMessage = $"Recenzija za \"{GameName.Trim()}\" je objavljena.";
        return RedirectToPage();
    }
}
