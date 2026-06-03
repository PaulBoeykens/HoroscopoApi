using HoroscopoApi.Domain.Enums;

namespace HoroscopoApi.Domain.Services;

public static class ZodiacCalculator
{
    public static ZodiacSign GetSign(DateOnly birthDate) =>
        (birthDate.Month, birthDate.Day) switch
        {
            (3, >= 21) or (4, <= 19) => ZodiacSign.Aries,
            (4, >= 20) or (5, <= 20) => ZodiacSign.Taurus,
            (5, >= 21) or (6, <= 20) => ZodiacSign.Gemini,
            (6, >= 21) or (7, <= 22) => ZodiacSign.Cancer,
            (7, >= 23) or (8, <= 22) => ZodiacSign.Leo,
            (8, >= 23) or (9, <= 22) => ZodiacSign.Virgo,
            (9, >= 23) or (10, <= 22) => ZodiacSign.Libra,
            (10, >= 23) or (11, <= 21) => ZodiacSign.Scorpio,
            (11, >= 22) or (12, <= 21) => ZodiacSign.Sagittarius,
            (12, >= 22) or (1, <= 19) => ZodiacSign.Capricorn,
            (1, >= 20) or (2, <= 18) => ZodiacSign.Aquarius,
            _ => ZodiacSign.Pisces
        };

    public static int GetDaysUntilNextBirthday(DateOnly birthDate, DateOnly today)
    {
        var nextBirthday = GetBirthdayInYear(birthDate, today.Year);

        if (nextBirthday < today)
            nextBirthday = GetBirthdayInYear(birthDate, today.Year + 1);

        return nextBirthday.DayNumber - today.DayNumber;
    }

    // Handles Feb 29 birthdays in non-leap years by using Feb 28
    private static DateOnly GetBirthdayInYear(DateOnly birthDate, int year)
    {
        if (birthDate.Month == 2 && birthDate.Day == 29 && !DateTime.IsLeapYear(year))
            return new DateOnly(year, 2, 28);

        return new DateOnly(year, birthDate.Month, birthDate.Day);
    }
}
