using HoroscopoApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HoroscopoApi.Infrastructure.Persistence.Configurations;

public class HoroscopeCacheConfiguration : IEntityTypeConfiguration<HoroscopeCache>
{
    public void Configure(EntityTypeBuilder<HoroscopeCache> builder)
    {
        builder.ToTable("HoroscopeCaches");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Sign)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(h => h.Date)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(h => h.Content)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(h => h.FetchedAt)
            .IsRequired();

        // Unique constraint ensures only 1 entry per sign+date
        builder.HasIndex(h => new { h.Sign, h.Date })
            .IsUnique()
            .HasDatabaseName("IX_HoroscopeCaches_Sign_Date");
    }
}
