using HoroscopoApi.Application.Common.Interfaces;
using HoroscopoApi.Application.Horoscope.DTOs;
using HoroscopoApi.Domain.Entities;
using HoroscopoApi.Domain.Exceptions;
using HoroscopoApi.Domain.Services;
using Microsoft.EntityFrameworkCore;
using HoroscopoApi.Domain.Enums;

namespace HoroscopoApi.Application.Horoscope.Services;

public class HoroscopeService : IHoroscopeService
{
    private readonly IApplicationDbContext _context;
    private readonly IHoroscopeApiClient _apiClient;
    private readonly ICurrentUserService _currentUser;

    public HoroscopeService(
        IApplicationDbContext context,
        IHoroscopeApiClient apiClient,
        ICurrentUserService currentUser)
    {
        _context = context;
        _apiClient = apiClient;
        _currentUser = currentUser;
    }

    public async Task<HoroscopeResponse> GetTodayHoroscopeAsync(CancellationToken ct = default)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == _currentUser.UserId, ct)
            ?? throw new NotFoundException("User", _currentUser.UserId);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var sign = user.ZodiacSign.ToString();
        var daysUntilBirthday = ZodiacCalculator.GetDaysUntilNextBirthday(user.BirthDate, today);

        // Cache strategy: 1 call per sign per day maximum
        var cached = await _context.HoroscopeCaches
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Sign == sign && h.Date == today, ct);

        string content;
        bool fromCache;

        if (cached is not null)
        {
            content = cached.Content;
            fromCache = true;
        }
        else
        {
            content = await _apiClient.GetHoroscopeAsync(sign, today, ct);
            fromCache = false;
            _context.HoroscopeCaches.Add(HoroscopeCache.Create(sign, today, content));
        }

        _context.QueryHistories.Add(QueryHistory.Create(user.Id, sign, content, daysUntilBirthday));
        await _context.SaveChangesAsync(ct);

        return new HoroscopeResponse(sign, content, today, daysUntilBirthday, fromCache);
    }

    public async Task<IReadOnlyList<QueryHistoryResponse>> GetQueryHistoryAsync(CancellationToken ct = default)
    {
        return await _context.QueryHistories
            .AsNoTracking()
            .Where(q => q.UserId == _currentUser.UserId)
            .OrderByDescending(q => q.QueriedAt)
            .Select(q => new QueryHistoryResponse(
                q.Id,
                q.Sign,
                q.HoroscopeContent,
                q.DaysUntilBirthday,
                q.QueriedAt))
            .ToListAsync(ct);
    }

    public async Task<ZodiacStatsResponse> GetZodiacStatsAsync(CancellationToken ct = default)
    {
        var raw = await _context.QueryHistories
            .AsNoTracking()
            .GroupBy(q => q.Sign)
            .Select(g => new { Sign = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToListAsync(ct);

        if (raw.Count == 0)
            return new ZodiacStatsResponse("N/A", 0, Array.Empty<SignStatItem>());

        var total = raw.Sum(s => s.Count);
        var items = raw
            .Select(s => new SignStatItem(s.Sign, s.Count, Math.Round((double)s.Count / total * 100, 2)))
            .ToList();

        return new ZodiacStatsResponse(items[0].Sign, total, items);
    }
}
