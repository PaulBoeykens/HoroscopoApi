namespace HoroscopoApi.Application.Auth.DTOs;

public record AuthResponse(
    string Token,
    string Username,
    string Email,
    string ZodiacSign,
    DateTime ExpiresAt
);
