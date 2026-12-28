using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apex.Portfolio.Persistence.Configurations.Issuer;

public class IssuerConfiguration : IEntityTypeConfiguration<Domain.Entities.Issuer.Issuer>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Issuer.Issuer> builder)
    {
        builder.HasKey(k => k.Id);

        builder.Property(p => p.Id)
            .HasColumnType("int")
            .ValueGeneratedOnAdd()
            .IsRequired();

        builder.Property(p => p.UserId)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(p => p.Name)
            .HasColumnType("character varying(128)")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(p => p.SectorId)
            .HasColumnType("int");

        builder.Property(p => p.SubSectorId)
            .HasColumnType("int");

        builder.Property(p => p.RiskRatingId)
            .HasColumnType("int");

        builder.Property(p => p.TrustLevelId)
            .HasColumnType("int");

        builder.Property(p => p.LegalFormId)
            .HasColumnType("int");

        builder.HasIndex(p => new { p.UserId, p.Name })
            .IsUnique();

        builder
            .HasOne(p => p.Sector)
            .WithMany()
            .HasForeignKey(k => k.SectorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.SubSector)
            .WithMany()
            .HasForeignKey(k => k.SubSectorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.RiskRating)
            .WithMany()
            .HasForeignKey(k => k.RiskRatingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.TrustLevel)
            .WithMany()
            .HasForeignKey(k => k.TrustLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.LegalForm)
            .WithMany()
            .HasForeignKey(k => k.LegalFormId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
