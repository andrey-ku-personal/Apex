using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apex.Portfolio.Persistance.Configurations.Bond;

public class BondViewConfiguration : IEntityTypeConfiguration<Domain.Entities.Bond.BondView>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Bond.BondView> builder)
    {
        builder.ToView("bond_view");

        builder.HasNoKey();

        builder.HasOne(v => v.Issuer)
            .WithMany()
            .HasForeignKey(v => new { v.IssuerId, v.UserId })
            .HasPrincipalKey(i => new { i.Id, i.UserId });

        builder.HasOne(v => v.Sector)
            .WithMany()
            .HasForeignKey(v => v.SectorId);

        builder.HasOne(v => v.CreditRating)
            .WithMany()
            .HasForeignKey(v => v.CreditRatingId);

        builder.HasOne(v => v.Currency)
            .WithMany()
            .HasForeignKey(v => v.CurrencyId);

        builder.HasOne(v => v.PaymentFrequency)
            .WithMany()
            .HasForeignKey(v => v.PaymentFrequencyId);
    }
}
