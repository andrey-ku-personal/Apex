using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apex.Portfolio.Persistence.Configurations.Bond;

public class BondOperationConfiguration : IEntityTypeConfiguration<Domain.Entities.Bond.BondOperation>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Bond.BondOperation> builder)
    {
        builder.ToTable("bond_operations");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .UseIdentityColumn()
            .IsRequired();

        builder.Property(p => p.BondTicker)
            .HasColumnType("character varying(64)")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(p => p.UserId)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(p => p.Type)
            .IsRequired();

        builder.Property(p => p.Date)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(p => p.Count)
            .IsRequired();

        builder.Property(p => p.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.Commission)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(p => p.Bond)
            .WithMany()
            .HasForeignKey(p => new { p.UserId, p.BondTicker })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.BondTicker, x.Date });
    }
}
