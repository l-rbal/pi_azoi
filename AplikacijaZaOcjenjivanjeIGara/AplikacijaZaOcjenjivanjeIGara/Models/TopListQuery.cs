namespace AplikacijaZaOcjenjivanjeIGara.Models;

public enum TimePeriod { AllTime, Year, Month }

public enum ReviewerType { All, Student, SocialStudent, OfficialReviewer }

public record TopListQuery(
    IReadOnlyList<string> Genres,
    IReadOnlyList<string> Tags,
    TimePeriod Period,
    ReviewerType ReviewerType,
    int Limit);
