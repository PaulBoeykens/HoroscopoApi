namespace HoroscopoApi.Application.Auth.DTOs;

public record RegisterRequest(
    string Username,
    string Email,
    string Password,
    DateOnly BirthDate
);
