using HoroscopoApi.Application.Common.Interfaces;
using HoroscopoApi.Application.Horoscope.Services;
using HoroscopoApi.Domain.Entities;
using HoroscopoApi.Domain.Enums;
using HoroscopoApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace HoroscopoApi.Tests.Application;

public class HoroscopeServiceCacheTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly Mock<IHoroscopeApiClient> _apiClientMock = new();
    private readonly Mock<ICurrentUserService> _currentUserMock = new();
    private readonly HoroscopeService _sut;

    public HoroscopeServiceCacheTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Isolated DB per test
            .Options;

        _dbContext = new AppDbContext(options);
        _currentUserMock.Setup(x => x.UserId).Returns(1);

        _sut = new HoroscopeService(_dbContext, _apiClientMock.Object, _currentUserMock.Object);
    }

    [Fact]
    public async Task GetTodayHoroscope_WhenCacheExists_ReturnsCachedContentWithoutCallingApi()
    {
        // Arrange
        await SeedUserAsync(ZodiacSign.Libra);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _dbContext.HoroscopeCaches.Add(HoroscopeCache.Create("Libra", today, "Horóscopo cacheado de Libra"));
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _sut.GetTodayHoroscopeAsync();

        // Assert
        result.FromCache.Should().BeTrue();
        result.Content.Should().Be("Horóscopo cacheado de Libra");
        result.Sign.Should().Be("Libra");

        _apiClientMock.Verify(
            x => x.GetHoroscopeAsync(It.IsAny<string>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()),
            Times.Never,
            "La API externa no debe ser llamada cuando el caché existe");
    }

    [Fact]
    public async Task GetTodayHoroscope_WhenNoCacheExists_CallsApiAndPersistsCache()
    {
        // Arrange
        await SeedUserAsync(ZodiacSign.Aries);

        _apiClientMock
            .Setup(x => x.GetHoroscopeAsync("Aries", It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Horóscopo fresco de Aries desde la API");

        // Act
        var result = await _sut.GetTodayHoroscopeAsync();

        // Assert
        result.FromCache.Should().BeFalse();
        result.Content.Should().Be("Horóscopo fresco de Aries desde la API");

        _apiClientMock.Verify(
            x => x.GetHoroscopeAsync("Aries", It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()),
            Times.Once,
            "La API externa debe ser llamada exactamente una vez cuando no hay caché");

        var cachedEntry = await _dbContext.HoroscopeCaches.FirstOrDefaultAsync(h => h.Sign == "Aries");
        cachedEntry.Should().NotBeNull("el resultado debe persistirse en caché");
        cachedEntry!.Content.Should().Be("Horóscopo fresco de Aries desde la API");
    }

    [Fact]
    public async Task GetTodayHoroscope_AlwaysPersistsQueryHistory()
    {
        // Arrange
        await SeedUserAsync(ZodiacSign.Leo);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _dbContext.HoroscopeCaches.Add(HoroscopeCache.Create("Leo", today, "Leo content"));
        await _dbContext.SaveChangesAsync();

        // Act
        await _sut.GetTodayHoroscopeAsync();

        // Assert
        var historyEntry = await _dbContext.QueryHistories.FirstOrDefaultAsync(q => q.UserId == 1);
        historyEntry.Should().NotBeNull("cada consulta debe registrarse en el historial");
        historyEntry!.Sign.Should().Be("Leo");
        historyEntry.HoroscopeContent.Should().Be("Leo content");
    }

    [Fact]
    public async Task GetTodayHoroscope_ReturnsDaysUntilBirthday()
    {
        // Arrange — birthday far in the future
        var user = User.Create("testuser", "test@example.com", "hash",
            new DateOnly(1990, 12, 25), ZodiacSign.Capricorn);
        _dbContext.Users.Add(user);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _dbContext.HoroscopeCaches.Add(HoroscopeCache.Create("Capricorn", today, "Capricorn content"));
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _sut.GetTodayHoroscopeAsync();

        // Assert
        result.DaysUntilBirthday.Should().BeGreaterThanOrEqualTo(0);
    }

    private async Task SeedUserAsync(ZodiacSign sign)
    {
        var birthDate = sign switch
        {
            ZodiacSign.Aries => new DateOnly(1990, 4, 5),
            ZodiacSign.Leo => new DateOnly(1990, 8, 1),
            ZodiacSign.Libra => new DateOnly(1990, 10, 5),
            ZodiacSign.Capricorn => new DateOnly(1990, 12, 25),
            _ => new DateOnly(1990, 6, 15)
        };

        var user = User.Create("testuser", "test@example.com", "hashedpwd", birthDate, sign);
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();
    }

    public void Dispose() => _dbContext.Dispose();
}
