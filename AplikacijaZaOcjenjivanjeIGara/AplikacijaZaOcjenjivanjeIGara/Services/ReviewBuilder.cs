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
    private string? _publisher;
    private string? _developer;
    private string? _genres;
    private string? _platform;
    private string? _difficulty;
    private decimal? _mainStoryHours;
    private decimal? _completionistHours;
    private int? _releaseYear;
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

    public ReviewBuilder WithGameDetails(
        string? publisher,
        string? developer,
        string? genres,
        string? platform,
        string? difficulty,
        decimal? mainStoryHours,
        decimal? completionistHours,
        int? releaseYear)
    {
        _publisher = Normalize(publisher);
        _developer = Normalize(developer);
        _genres = Normalize(genres);
        _platform = Normalize(platform);
        _difficulty = Normalize(difficulty);
        _mainStoryHours = ValidateHours(mainStoryHours, nameof(mainStoryHours));
        _completionistHours = ValidateHours(completionistHours, nameof(completionistHours));
        if (releaseYear is < 1970 or > 2100)
            throw new ArgumentOutOfRangeException(nameof(releaseYear), "Godina izdanja mora biti između 1970 i 2100.");
        _releaseYear = releaseYear;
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
            Publisher = _publisher,
            Developer = _developer,
            Genres = _genres,
            Platform = _platform,
            Difficulty = _difficulty,
            MainStoryHours = _mainStoryHours,
            CompletionistHours = _completionistHours,
            ReleaseYear = _releaseYear,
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

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static decimal? ValidateHours(decimal? hours, string paramName)
    {
        if (hours is < 0 or > 1000)
            throw new ArgumentOutOfRangeException(paramName, "Vrijeme igranja mora biti između 0 i 1000 sati.");
        return hours;
    }

    private static int ValidateScore(int score, string paramName)
    {
        if (score is < 1 or > 10)
            throw new ArgumentOutOfRangeException(paramName, "Ocjena mora biti između 1 i 10.");
        return score;
    }
}
