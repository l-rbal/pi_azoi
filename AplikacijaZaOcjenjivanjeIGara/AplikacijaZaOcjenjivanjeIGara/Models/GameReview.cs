namespace AplikacijaZaOcjenjivanjeIGara.Models;

public class GameReview
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string GameName { get; set; } = "";
    public int Graphics { get; set; }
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
