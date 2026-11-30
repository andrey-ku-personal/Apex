using Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using Riok.Mapperly.Abstractions;
using IssuerEntity = Apex.Portfolio.Domain.Entities.Issuer.Issuer;

namespace Apex.Portfolio.Features.Modules.Issuers.Details;

public class IssuerModel
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public string Name { get; set; } = default!;
    public InstrumentMetadataModel? Sector { get; set; }
    public InstrumentMetadataModel? Rating { get; set; }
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
