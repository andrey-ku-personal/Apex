using System.Text.Json.Serialization;
using Apex.Portfolio.Features.Modules.Issuers;
using Riok.Mapperly.Abstractions;
using BondEntity = Apex.Portfolio.Domain.Entities.Bond.Bond;

namespace Apex.Portfolio.Features.Modules.Bonds.Issuance;

public class BondModel
{
    public string Ticker { get; set; } = default!;

    [JsonIgnore]
    public string UserId { get; set; } = null!;
    public IssuerModel? Issuer { get; set; }

    public int CurrencyId { get; set; }
    public int PaymentFrequencyId { get; set; }
    public int? IndexCurrencyId { get; set; }
    public decimal? IndexCurrencyRate { get; set; }

    public DateOnly PlacementDate { get; set; }
    public DateOnly MaturityDate { get; set; }
    public int PaymentDay { get; set; }

    public decimal ParPrice { get; set; }
    public decimal Rate { get; set; }
    public bool IsRefinancingLinked { get; set; }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class BondMapper
{
#pragma warning disable RMG020
#pragma warning disable RMG012

    public partial BondModel MapToModel(BondEntity entity);

#pragma warning restore RMG020
#pragma warning restore RMG012
}
