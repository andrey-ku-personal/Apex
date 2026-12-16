using Apex.Portfolio.Domain.Entities.Metadata;
using Apex.Portfolio.Domain.Enums;
using Riok.Mapperly.Abstractions;
using MetadataEntity = Apex.Portfolio.Domain.Abstractions.Metadata;

namespace Apex.Portfolio.Features.Modules.Metadata;

public class MetadataModel
{
    public int Id { get; set; }
    public MetadataType Type { get; set; }
    public string Name { get; set; } = default!;
    public string? Data { get; set; }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class MetadataMapper
{
#pragma warning disable RMG020
#pragma warning disable RMG012
    public partial MetadataModel MapToModel(MetadataEntity entity);

#pragma warning restore RMG020
#pragma warning restore RMG012

    public MetadataModel Map(MetadataEntity entity)
    {
        var model = MapToModel(entity);

        if (entity is Broker broker)
            model.Data = broker.Data;

        return model;
    }
}
