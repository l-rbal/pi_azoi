namespace AplikacijaZaOcjenjivanjeIGara.Models;

public class User
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Student;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}