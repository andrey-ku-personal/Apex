namespace Apex.Portfolio.Domain.Entities.InstrumentMetadata;

public class Rating : Abstractions.InstrumentMetadata
{
    public Rating()
    {
        Type = Enums.MetadataType.Rating;
    }
}