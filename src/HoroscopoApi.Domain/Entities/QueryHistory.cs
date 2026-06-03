namespace HoroscopoApi.Domain.Entities;

public class QueryHistory
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public string Sign { get; private set; } = string.Empty;
    public string HoroscopeContent { get; private set; } = string.Empty;
    public int DaysUntilBirthday { get; private set; }
    public DateTime QueriedAt { get; private set; }

    public User User { get; private set; } = null!;

    private QueryHistory() { } // Required by EF Core

    public static QueryHistory Create(int userId, string sign, string content, int daysUntilBirthday)
    {
        return new QueryHistory
        {
            UserId = userId,
            Sign = sign,
            HoroscopeContent = content,
            DaysUntilBirthday = daysUntilBirthday,
            QueriedAt = DateTime.UtcNow
        };
    }
}
