using HoroscopoApi.Application.Common.Interfaces;
using HoroscopoApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HoroscopoApi.Infrastructure.Persistence;

public class AppDbContext : DbContext, IApplicationDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<HoroscopeCache> HoroscopeCaches => Set<HoroscopeCache>();
    public DbSet<QueryHistory> QueryHistories => Set<QueryHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
