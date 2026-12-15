using AplikacijaZaOcjenjivanjeIGara.Models;

namespace AplikacijaZaOcjenjivanjeIGara.Services;

public class TopListQueryBuilder
{
    private readonly List<string> _genres = [];
    private readonly List<string> _tags = [];
    private TimePeriod _period = TimePeriod.AllTime;
    private ReviewerType _reviewerType = ReviewerType.All;
    private int _limit = 10;

    public TopListQueryBuilder WithGenre(string genre)
    {
        _genres.Add(genre);
        return this;
    }

    public TopListQueryBuilder WithTag(string tag)
    {
        _tags.Add(tag);
        return this;
    }

    public TopListQueryBuilder InPeriod(TimePeriod period)
    {
        _period = period;
        return this;
    }

    public TopListQueryBuilder RatedBy(ReviewerType type)
    {
        _reviewerType = type;
        return this;
    }

    public TopListQueryBuilder Take(int limit)
    {
        if (limit is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(limit), "Limit mora biti između 1 i 100");
        _limit = limit;
        return this;
    }

    public TopListQuery Build() =>
        new(_genres.ToList(), _tags.ToList(), _period, _reviewerType, _limit);
}
