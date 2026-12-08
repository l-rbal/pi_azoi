namespace AplikacijaZaOcjenjivanjeIGara.Models;

public record RegisterRequest(string FullName, string Email, string Password, string ConfirmPassword);