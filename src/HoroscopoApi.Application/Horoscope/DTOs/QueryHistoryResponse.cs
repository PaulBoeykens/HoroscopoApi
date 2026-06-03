namespace HoroscopoApi.Application.Horoscope.DTOs;

public record QueryHistoryResponse(
    int Id,
    string Sign,
    string HoroscopeContent,
    int DaysUntilBirthday,
    DateTime QueriedAt
);
