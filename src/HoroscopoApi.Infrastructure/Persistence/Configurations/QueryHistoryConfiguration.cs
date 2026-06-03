using HoroscopoApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HoroscopoApi.Infrastructure.Persistence.Configurations;

public class QueryHistoryConfiguration : IEntityTypeConfiguration<QueryHistory>
{
    public void Configure(EntityTypeBuilder<QueryHistory> builder)
    {
        builder.ToTable("QueryHistories");

        builder.HasKey(q => q.Id);

        builder.Property(q => q.Sign)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(q => q.HoroscopeContent)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(q => q.DaysUntilBirthday)
            .IsRequired();

        builder.Property(q => q.QueriedAt)
            .IsRequired();

        builder.HasOne(q => q.User)
            .WithMany()
            .HasForeignKey(q => q.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(q => new { q.UserId, q.QueriedAt })
            .HasDatabaseName("IX_QueryHistories_UserId_QueriedAt");
    }
}
