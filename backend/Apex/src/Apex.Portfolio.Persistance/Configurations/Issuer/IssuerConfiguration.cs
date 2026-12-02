using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apex.Portfolio.Persistance.Configurations.Issuer;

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

        builder.Property(p => p.RatingId)
            .HasColumnType("int");

        builder.HasIndex(p => new { p.UserId, p.Name })
            .IsUnique();

        builder
            .HasOne(p => p.Sector)
            .WithMany()
            .HasForeignKey(k => k.SectorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.Rating)
            .WithMany()
            .HasForeignKey(k => k.RatingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
