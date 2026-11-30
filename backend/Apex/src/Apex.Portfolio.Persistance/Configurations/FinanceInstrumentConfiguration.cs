using Apex.Portfolio.Domain.Abstractions;
using Apex.Portfolio.Persistance.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apex.Portfolio.Persistance.Configurations;

public class FinanceInstrumentConfiguration : IEntityTypeConfiguration<FinanceInstrument>
{
    public void Configure(EntityTypeBuilder<FinanceInstrument> builder)
    {
        builder.ToTable("FinanceInstrument");

        builder.HasKey(k => k.Ticker);

        builder.Property(p => p.Ticker)
            .HasColumnName("Ticker")
            .HasColumnType("character varying(64)")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(p => p.UserId)
            .HasColumnName("UserId")
            .HasMaxLength(64)
            .IsRequired();

        builder.HasIndex(x => x.UserId);

        builder.Property(p => p.IssuerId)
           .HasColumnName("IssuerId")
           .HasColumnType("int")
           .IsRequired();

        builder.HasOne(p => p.Issuer)
            .WithMany(i => i.FinanceInstruments)
            .HasForeignKey(k => new { k.IssuerId, k.UserId })
            .HasPrincipalKey(i => new { i.Id, i.UserId })
            .OnDelete(DeleteBehavior.Restrict);

        builder.AddAnalyticalEntityColumns();
    }
}
