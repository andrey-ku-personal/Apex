using Apex.Portfolio.Domain.Entities.Metadata;

namespace Apex.Portfolio.Domain.Entities.Bond;

public class BondView
{
    public string Ticker { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public int IssuerId { get; set; }
    public int? SectorId { get; set; }
    public int? CreditRatingId { get; set; }
    public int CurrencyId { get; set; }
    public int PaymentFrequencyId { get; set; }

    public DateOnly PlacementDate { get; set; }
    public DateOnly MaturityDate { get; set; }
    public int PaymentDay { get; set; }

    public decimal ParPrice { get; set; }
    public decimal Rate { get; set; }
    public bool IsRefinancingLinked { get; set; }

    public Issuer.Issuer? Issuer { get; set; }
    public Sector? Sector { get; set; }
    public CreditRating? CreditRating { get; set; }
    public Currency? Currency { get; set; }
    public PaymentFrequency? PaymentFrequency { get; set; }
}
