namespace HoroscopoApi.Application.Auth.DTOs;

public record UserProfileResponse(
    int Id,
    string Username,
    string Email,
    DateOnly BirthDate,
    string ZodiacSign,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
