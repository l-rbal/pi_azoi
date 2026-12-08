namespace AplikacijaZaOcjenjivanjeIGara.Models;

// Servisi vraćaju ovaj objekt kako bi stranica znala je li radnja uspjela i, ako nije, zašto
// Errors sadrži poruke za korisnika (npr. "Lozinke se ne podudaraju")
// Koristi se umjesto iznimki jer su neuspjele validacije očekivane
public record OperationResult(bool Success, IReadOnlyList<string> Errors)
{
    /// <summary>Stvara uspješan rezultat bez grešaka</summary>
    public static OperationResult Ok() => new(true, []);

    /// <summary>Stvara neuspješan rezultat s jednom ili više poruka o greškama za prikaz korisniku</summary>
    public static OperationResult Fail(IEnumerable<string> errors) => new(false, errors.ToList());
}