namespace HoroscopoApi.Domain.Entities;

public class HoroscopeCache
{
    public int Id { get; private set; }
    public string Sign { get; private set; } = string.Empty;
    public DateOnly Date { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public DateTime FetchedAt { get; private set; }

    private HoroscopeCache() { } // Required by EF Core

    public static HoroscopeCache Create(string sign, DateOnly date, string content)
    {
        return new HoroscopeCache
        {
            Sign = sign,
            Date = date,
            Content = content,
            FetchedAt = DateTime.UtcNow
        };
    }
}
