namespace Apex.Portfolio.Domain.Entities.Metadata;

public class Broker : Abstractions.Metadata
{
    public string? Data { get; set; }

    public Broker()
    {
        Type = Enums.MetadataType.Broker;
    }
}
