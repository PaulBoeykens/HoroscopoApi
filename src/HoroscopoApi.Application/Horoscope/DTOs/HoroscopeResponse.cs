namespace HoroscopoApi.Application.Horoscope.DTOs;

public record HoroscopeResponse(
    string Sign,
    string Content,
    DateOnly Date,
    int DaysUntilBirthday,
    bool FromCache
);
