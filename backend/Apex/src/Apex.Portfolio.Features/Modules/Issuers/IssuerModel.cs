using System.Text.Json.Serialization;
using Apex.Portfolio.Features.Modules.Metadata;
using Riok.Mapperly.Abstractions;
using IssuerEntity = Apex.Portfolio.Domain.Entities.Issuer.Issuer;

namespace Apex.Portfolio.Features.Modules.Issuers;

public class IssuerModel
{
    public int Id { get; set; }

    [JsonIgnore]
    public string UserId { get; set; } = null!;
    public string Name { get; set; } = default!;
    public MetadataModel? Sector { get; set; }
    public MetadataModel? SubSector { get; set; }
    public MetadataModel? CreditRating { get; set; }
    public MetadataModel? TrustRating { get; set; }
    public MetadataModel? LegalForm { get; set; }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class IssuerMapper
{
#pragma warning disable RMG020
#pragma warning disable RMG012

    public partial IssuerModel MapToModel(IssuerEntity entity);

#pragma warning restore RMG020
#pragma warning restore RMG012
}
