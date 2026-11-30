using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apex.Portfolio.Persistance.Configurations.Issuer;

public class IssuerConfiguration : IEntityTypeConfiguration<Domain.Entities.Issuer.Issuer>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Issuer.Issuer> builder)
    {
        builder.ToTable("Issuer");

        builder.HasKey(k => k.Id);

        builder.Property(p => p.Id)
            .HasColumnName("Id")
            .HasColumnType("int")
            .ValueGeneratedOnAdd()
            .IsRequired();

        builder.Property(p => p.UserId)
            .HasColumnName("UserId")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(p => p.Name)
            .HasColumnName("Name")
            .HasColumnType("character varying(128)")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(p => p.SectorId)
            .HasColumnName("SectorId")
            .HasColumnType("int");

        builder.Property(p => p.RatingId)
            .HasColumnName("RatingId")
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
