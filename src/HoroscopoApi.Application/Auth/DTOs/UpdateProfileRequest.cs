namespace HoroscopoApi.Application.Auth.DTOs;

public record UpdateProfileRequest(
    string? Email,
    string? CurrentPassword,
    string? NewPassword,
    DateOnly? BirthDate
);
