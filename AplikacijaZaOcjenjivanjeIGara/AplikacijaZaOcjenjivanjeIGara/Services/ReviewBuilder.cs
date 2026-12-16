using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public class ReviewBuilder(string gameName, string text)
{
    private string _gameName = ValidateNonEmpty(gameName, nameof(gameName));
    private string _text = ValidateNonEmpty(text, nameof(text));
    private int? _graphics;
    private int? _gameplay;
    private int? _sound;
    private int? _story;
    private string? _pcSpecs;
    private bool _receivedForFree;
    private bool _isVerifiedOwner;
    private readonly List<string> _coAuthors = [];

    public ReviewBuilder WithSegmentScores(int graphics, int gameplay, int sound, int story)
    {
        _graphics = ValidateScore(graphics, nameof(graphics));
        _gameplay = ValidateScore(gameplay, nameof(gameplay));
        _sound = ValidateScore(sound, nameof(sound));
        _story = ValidateScore(story, nameof(story));
        return this;
    }

    public ReviewBuilder WithSystemSpecs(string? pcSpecs)
    {
        _pcSpecs = string.IsNullOrWhiteSpace(pcSpecs) ? null : pcSpecs.Trim();
        return this;
    }

    public ReviewBuilder AsFreeCopy(bool receivedForFree = true)
    {
        _receivedForFree = receivedForFree;
        return this;
    }

    public ReviewBuilder AsVerifiedOwner(bool isVerified = true)
    {
        _isVerifiedOwner = isVerified;
        return this;
    }

    public ReviewBuilder WithCoAuthor(string coAuthor)
    {
        if (!string.IsNullOrWhiteSpace(coAuthor))
            _coAuthors.Add(coAuthor.Trim());
        return this;
    }

    public ReviewBuilder WithCoAuthors(IEnumerable<string> coAuthors)
    {
        foreach (var author in coAuthors)
            WithCoAuthor(author);
        return this;
    }

    public GameReview Build()
    {
        if (_graphics is null || _gameplay is null || _sound is null || _story is null)
            throw new InvalidOperationException("Sve ocjene po segmentima (grafika, igrivost, zvuk, priča) moraju biti postavljene prije poziva Build().");

        return new GameReview
        {
            GameName = _gameName.Trim(),
            Graphics = _graphics.Value,
            Gameplay = _gameplay.Value,
            Sound = _sound.Value,
            Story = _story.Value,
            PcSpecs = _pcSpecs,
            ReceivedForFree = _receivedForFree,
            Text = _text.Trim()
        };
    }

    private static string ValidateNonEmpty(string value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Polje ne može biti prazno.", paramName);
        return value;
    }

    private static int ValidateScore(int score, string paramName)
    {
        if (score is < 1 or > 10)
            throw new ArgumentOutOfRangeException(paramName, "Ocjena mora biti između 1 i 10.");
        return score;
    }
}
