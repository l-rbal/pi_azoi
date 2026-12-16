namespace AplikacijaZaOcjenjivanjeIGara.Models;

public class GameReview
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string GameName { get; set; } = "";
    public string? ReviewerName { get; set; }
    public string? Publisher { get; set; }
    public string? Developer { get; set; }
    public string? Genres { get; set; }
    public string? Platform { get; set; }
    public string? Difficulty { get; set; }
    public decimal? MainStoryHours { get; set; }
    public decimal? CompletionistHours { get; set; }
    public int? ReleaseYear { get; set; }
    public int Graphics { get; set;}
    public int Gameplay { get; set; }
    public int Sound { get; set; }
    public int Story { get; set; }
    public string? PcSpecs { get; set; }
    public bool ReceivedForFree { get; set; }
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    // Prosječna ocjena iz četiri kategorije
    public double AverageScore => (Graphics + Gameplay + Sound + Story) / 4.0;
}
