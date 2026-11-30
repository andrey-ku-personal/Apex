using Apex.Portfolio.Domain.Entities.Issuer;

namespace Apex.Portfolio.Domain.Abstractions;

public abstract class FinanceInstrument : AnalyticalEntity
{
    public string Ticker { get; set; } = default!;
    public string UserId { get; set; } = null!;
    public int IssuerId { get; set; }

    public Issuer? Issuer { get; set; }
}
