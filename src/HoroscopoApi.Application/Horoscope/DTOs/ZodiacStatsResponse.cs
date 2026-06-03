namespace HoroscopoApi.Application.Horoscope.DTOs;

public record ZodiacStatsResponse(
    string MostSearchedSign,
    int TotalSearches,
    IReadOnlyList<SignStatItem> AllSigns
);

public record SignStatItem(string Sign, int Count, double Percentage);
