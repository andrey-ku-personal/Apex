using Apex.Portfolio.Domain.Entities.Metadata;
using Apex.Portfolio.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apex.Portfolio.Persistance.Configurations.Metadata;

public class MetadataConfiguration : IEntityTypeConfiguration<Domain.Abstractions.Metadata>
{
    public void Configure(EntityTypeBuilder<Domain.Abstractions.Metadata> builder)
    {
        builder.HasKey(k => k.Id);

        builder.Property(p => p.Id)
            .HasColumnType("int")
            .ValueGeneratedOnAdd()
            .IsRequired();

        builder.Property(p => p.Name)
            .HasColumnType("character varying(128)")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(p => p.Type)
            .HasColumnType("smallint")
            .IsRequired();

        builder.Property(p => p.Priority)
            .HasColumnType("int")
            .IsRequired();

        builder.HasDiscriminator(p => p.Type)
            .HasValue<Currency>(MetadataType.Currency)
            .HasValue<PaymentFrequency>(MetadataType.PaymentFrequency)
            .HasValue<Sector>(MetadataType.Sector)
            .HasValue<CreditRating>(MetadataType.CreditRating)
            .HasValue<Broker>(MetadataType.Broker)
            .HasValue<SubSector>(MetadataType.SubSector)
            .HasValue<TrustRating>(MetadataType.TrustRating)
            .HasValue<LegalForm>(MetadataType.LegalForm);

        builder.HasIndex(p => new { p.Type, p.Name })
            .IsUnique();
    }
}
