using HoroscopoApi.Domain.Enums;
using HoroscopoApi.Domain.Services;

namespace HoroscopoApi.Tests.Domain;

public class ZodiacCalculatorTests
{
    [Theory]
    [InlineData(3, 21, ZodiacSign.Aries)]
    [InlineData(4, 19, ZodiacSign.Aries)]
    [InlineData(4, 20, ZodiacSign.Taurus)]
    [InlineData(5, 20, ZodiacSign.Taurus)]
    [InlineData(5, 21, ZodiacSign.Gemini)]
    [InlineData(6, 20, ZodiacSign.Gemini)]
    [InlineData(6, 21, ZodiacSign.Cancer)]
    [InlineData(7, 22, ZodiacSign.Cancer)]
    [InlineData(7, 23, ZodiacSign.Leo)]
    [InlineData(8, 22, ZodiacSign.Leo)]
    [InlineData(8, 23, ZodiacSign.Virgo)]
    [InlineData(9, 22, ZodiacSign.Virgo)]
    [InlineData(9, 23, ZodiacSign.Libra)]
    [InlineData(10, 22, ZodiacSign.Libra)]
    [InlineData(10, 23, ZodiacSign.Scorpio)]
    [InlineData(11, 21, ZodiacSign.Scorpio)]
    [InlineData(11, 22, ZodiacSign.Sagittarius)]
    [InlineData(12, 21, ZodiacSign.Sagittarius)]
    [InlineData(12, 22, ZodiacSign.Capricorn)]
    [InlineData(1, 19, ZodiacSign.Capricorn)]
    [InlineData(1, 20, ZodiacSign.Aquarius)]
    [InlineData(2, 18, ZodiacSign.Aquarius)]
    [InlineData(2, 19, ZodiacSign.Pisces)]
    [InlineData(3, 20, ZodiacSign.Pisces)]
    public void GetSign_AllBoundaryDates_ReturnsCorrectSign(int month, int day, ZodiacSign expected)
    {
        var birthDate = new DateOnly(2000, month, day);

        var result = ZodiacCalculator.GetSign(birthDate);

        result.Should().Be(expected);
    }

    [Fact]
    public void GetSign_LeapYearFeb29_ReturnsPisces()
    {
        var result = ZodiacCalculator.GetSign(new DateOnly(2000, 2, 29));

        result.Should().Be(ZodiacSign.Pisces);
    }

    [Fact]
    public void GetSign_MidAries_ReturnsAries()
    {
        var result = ZodiacCalculator.GetSign(new DateOnly(1990, 4, 5));

        result.Should().Be(ZodiacSign.Aries);
    }
}
