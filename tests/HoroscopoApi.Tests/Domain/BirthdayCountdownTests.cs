using HoroscopoApi.Domain.Services;

namespace HoroscopoApi.Tests.Domain;

public class BirthdayCountdownTests
{
    [Fact]
    public void GetDaysUntilNextBirthday_BirthdayIsToday_ReturnsZero()
    {
        var today = new DateOnly(2024, 6, 15);
        var birthDate = new DateOnly(1990, 6, 15);

        var result = ZodiacCalculator.GetDaysUntilNextBirthday(birthDate, today);

        result.Should().Be(0);
    }

    [Fact]
    public void GetDaysUntilNextBirthday_BirthdayIsTomorrow_ReturnsOne()
    {
        var today = new DateOnly(2024, 6, 15);
        var birthDate = new DateOnly(1990, 6, 16);

        var result = ZodiacCalculator.GetDaysUntilNextBirthday(birthDate, today);

        result.Should().Be(1);
    }

    [Fact]
    public void GetDaysUntilNextBirthday_BirthdayAlreadyPassedThisYear_ReturnsNextYearDays()
    {
        var today = new DateOnly(2024, 6, 15);
        var birthDate = new DateOnly(1990, 6, 10);

        var result = ZodiacCalculator.GetDaysUntilNextBirthday(birthDate, today);

        var expected = new DateOnly(2025, 6, 10).DayNumber - today.DayNumber;
        result.Should().Be(expected);
    }

    [Fact]
    public void GetDaysUntilNextBirthday_BirthdayAcrossYearEnd_ReturnsCorrectDays()
    {
        var today = new DateOnly(2024, 12, 31);
        var birthDate = new DateOnly(1990, 1, 1);

        var result = ZodiacCalculator.GetDaysUntilNextBirthday(birthDate, today);

        result.Should().Be(1);
    }

    [Fact]
    public void GetDaysUntilNextBirthday_LeapDayBirthdayInNonLeapYear_UsesFeb28()
    {
        var today = new DateOnly(2025, 2, 27); // 2025 is not a leap year
        var birthDate = new DateOnly(2000, 2, 29);

        var result = ZodiacCalculator.GetDaysUntilNextBirthday(birthDate, today);

        // Feb 28 of 2025 is the effective birthday = 1 day away
        result.Should().Be(1);
    }

    [Fact]
    public void GetDaysUntilNextBirthday_LeapDayBirthdayInLeapYear_ReturnsCorrectDays()
    {
        var today = new DateOnly(2028, 2, 28); // 2028 is a leap year
        var birthDate = new DateOnly(2000, 2, 29);

        var result = ZodiacCalculator.GetDaysUntilNextBirthday(birthDate, today);

        result.Should().Be(1);
    }
}
