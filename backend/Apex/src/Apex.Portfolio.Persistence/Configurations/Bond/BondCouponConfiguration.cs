using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apex.Portfolio.Persistence.Configurations.Bond;

public class BondCouponConfiguration : IEntityTypeConfiguration<Domain.Entities.Bond.BondCoupon>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Bond.BondCoupon> builder)
    {
        builder.ToTable("bond_coupons");

        builder.HasKey(x => new { x.UserId, x.BondTicker, x.Date });

        builder.Property(p => p.BondTicker)
            .HasColumnType("character varying(64)")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(p => p.UserId)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(p => p.Date)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(p => p.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(p => p.Bond)
            .WithMany()
            .HasForeignKey(p => new { p.UserId, p.BondTicker })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
