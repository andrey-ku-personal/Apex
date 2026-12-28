using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apex.Portfolio.Persistence.Configurations.Bond;

public class BondConfiguration : IEntityTypeConfiguration<Domain.Entities.Bond.Bond>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Bond.Bond> builder)
    {
        builder.Property(p => p.CurrencyId)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(p => p.PaymentFrequencyId)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(p => p.IndexCurrencyId)
            .HasColumnType("int")
            .IsRequired(false);

        builder.Property(p => p.IndexCurrencyRate)
            .HasPrecision(9, 4)
            .IsRequired(false);

        builder.Property(p => p.PlacementDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(p => p.MaturityDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(p => p.PaymentDay)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(p => p.ParPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.Rate)
            .HasPrecision(9, 4)
            .IsRequired();

        builder.Property(p => p.IsRefinancingLinked)
            .HasColumnType("boolean")
            .IsRequired();

        builder.HasOne(p => p.Currency)
            .WithMany()
            .HasForeignKey(k => k.CurrencyId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.IndexCurrency)
            .WithMany()
            .HasForeignKey(k => k.IndexCurrencyId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.PaymentFrequency)
            .WithMany()
            .HasForeignKey(k => k.PaymentFrequencyId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
