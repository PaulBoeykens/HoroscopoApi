namespace HoroscopoApi.Application.Common.Interfaces;

public interface IHoroscopeApiClient
{
    Task<string> GetHoroscopeAsync(string sign, DateOnly date, CancellationToken cancellationToken = default);
}
