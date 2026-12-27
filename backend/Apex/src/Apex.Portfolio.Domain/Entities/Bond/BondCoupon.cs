using Apex.Portfolio.Domain.Abstractions;

namespace Apex.Portfolio.Domain.Entities.Bond;

public class BondCoupon : AnalyticalEntity
{
    public string BondTicker { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }

    public virtual Bond Bond { get; set; } = default!;
}
