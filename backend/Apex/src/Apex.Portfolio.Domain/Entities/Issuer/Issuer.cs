using Apex.Portfolio.Domain.Abstractions;
using Apex.Portfolio.Domain.Entities.Metadata;

namespace Apex.Portfolio.Domain.Entities.Issuer;

public class Issuer
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public string Name { get; set; } = default!;
    public int? SectorId { get; set; }
    public int? SubSectorId { get; set; }
    public int? CreditRatingId { get; set; }
    public int? TrustRatingId { get; set; }
    public int? LegalFormId { get; set; }

    public Sector? Sector { get; set; }
    public SubSector? SubSector { get; set; }
    public CreditRating? CreditRating { get; set; }
    public TrustRating? TrustRating { get; set; }
    public LegalForm? LegalForm { get; set; }

    public ICollection<FinanceInstrument>? FinanceInstruments { get; set; }
}
