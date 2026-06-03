using HoroscopoApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HoroscopoApi.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<HoroscopeCache> HoroscopeCaches { get; }
    DbSet<QueryHistory> QueryHistories { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
