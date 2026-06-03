using HoroscopoApi.Domain.Enums;

namespace HoroscopoApi.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateOnly BirthDate { get; private set; }
    public ZodiacSign ZodiacSign { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private User() { } // Required by EF Core

    public static User Create(
        string username,
        string email,
        string passwordHash,
        DateOnly birthDate,
        ZodiacSign zodiacSign)
    {
        return new User
        {
            Username = username,
            Email = email,
            PasswordHash = passwordHash,
            BirthDate = birthDate,
            ZodiacSign = zodiacSign,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateEmail(string email)
    {
        Email = email;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePassword(string passwordHash)
    {
        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateBirthDate(DateOnly birthDate, ZodiacSign zodiacSign)
    {
        BirthDate = birthDate;
        ZodiacSign = zodiacSign;
        UpdatedAt = DateTime.UtcNow;
    }
}
