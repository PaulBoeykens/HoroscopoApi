using HoroscopoApi.Application.Horoscope.DTOs;

namespace HoroscopoApi.Application.Horoscope.Services;

public interface IHoroscopeService
{
    Task<HoroscopeResponse> GetTodayHoroscopeAsync(CancellationToken ct = default);
    Task<IReadOnlyList<QueryHistoryResponse>> GetQueryHistoryAsync(CancellationToken ct = default);
    Task<ZodiacStatsResponse> GetZodiacStatsAsync(CancellationToken ct = default);
}
