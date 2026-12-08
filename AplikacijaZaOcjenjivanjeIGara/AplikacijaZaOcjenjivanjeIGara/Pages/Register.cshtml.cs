using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Pages;

public class RegisterModel(IRegistrationService registration) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Unesite ime i prezime")]
    public string FullName { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Unesite e-mail"), EmailAddress(ErrorMessage = "Neispravan e-mail")]
    public string Email { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Unesite lozinku"), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Ponovite lozinku"), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var result = await registration.RegisterAsync(
            new RegisterRequest(FullName, Email, Password, ConfirmPassword));

        if (!result.Success)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error);
            return Page();
        }

        return RedirectToPage("/Index");
    }
}