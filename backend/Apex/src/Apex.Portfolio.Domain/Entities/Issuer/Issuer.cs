using Apex.Portfolio.Domain.Abstractions;
using Apex.Portfolio.Domain.Entities.InstrumentMetadata;

namespace Apex.Portfolio.Domain.Entities.Issuer;

public class Issuer
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public string Name { get; set; } = default!;
    public int? SectorId { get; set; }
    public int? RatingId { get; set; }

    public Sector? Sector { get; set; }
    public Rating? Rating { get; set; }
    
    public ICollection<FinanceInstrument>? FinanceInstruments { get; set; }
}