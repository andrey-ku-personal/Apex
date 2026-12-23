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
    public int? RiskRatingId { get; set; }
    public int? TrustLevelId { get; set; }
    public int? LegalFormId { get; set; }

    public Sector? Sector { get; set; }
    public SubSector? SubSector { get; set; }
    public RiskRating? RiskRating { get; set; }
    public TrustLevel? TrustLevel { get; set; }
    public LegalForm? LegalForm { get; set; }

    public ICollection<FinanceInstrument>? FinanceInstruments { get; set; }
}
