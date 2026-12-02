using System.Linq.Expressions;
using System.Security.Claims;
using Apex.Portfolio.Factories;
using Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Pagination;
using Apex.Shared.Core.Pagination.Expressions;
using Apex.Shared.Core.Pagination.Models;
using Apex.Shared.Core.Services;
using Apex.Shared.Models.Pagination;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using Riok.Mapperly.Abstractions;
using BondViewEntity = Apex.Portfolio.Domain.Entities.Bond.BondView;

namespace Apex.Portfolio.Features.Modules.Bonds.Details;

public class GetListFilter : PageFilter
{
    public GetListFilter()
    {
        SortBy = "Ticker";
    }

    public string UserId { get; set; } = null!;
    public int? CurrencyId { get; set; }
    public int? PaymentFrequencyId { get; set; }
    public int? SectorId { get; set; }
    public int? RatingId { get; set; }
}

public class GetListFilterValidator : AbstractValidator<GetListFilter>
{
    public GetListFilterValidator()
    {
        RuleFor(x => x.UserId).NotNull().NotEmpty().MaximumLength(64);
        RuleFor(x => x.CurrencyId).GreaterThan(0).When(x => x.CurrencyId.HasValue);
        RuleFor(x => x.PaymentFrequencyId).GreaterThan(0).When(x => x.PaymentFrequencyId.HasValue);
        RuleFor(x => x.SectorId).GreaterThan(0).When(x => x.SectorId.HasValue);
        RuleFor(x => x.RatingId).GreaterThan(0).When(x => x.RatingId.HasValue);
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.FreeText).MaximumLength(64);
    }
}

public class IssuerRefModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
}

public class BondListViewModel
{
    public string Ticker { get; set; } = default!;
    public IssuerRefModel Issuer { get; set; } = null!;
    public InstrumentMetadataModel? Sector { get; set; }
    public InstrumentMetadataModel? Rating { get; set; }
    public InstrumentMetadataModel Currency { get; set; } = null!;
    public InstrumentMetadataModel PaymentFrequency { get; set; } = null!;
    public decimal Rate { get; set; }
    public DateOnly MaturityDate { get; set; }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class BondListViewMapper
{
    public BondListQuery MapToQuery(GetListFilter filter) => new()
    {
        UserId = filter.UserId,
        Data = filter,
        SortBy = filter.SortBy,
        IsAscending = filter.IsAscending
    };

#pragma warning disable RMG020
#pragma warning disable RMG012

    public partial BondListViewModel MapToModel(BondViewEntity view);

    public partial List<BondListViewModel> MapToModel(List<BondViewEntity> views);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class GetListHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation)
    : GetListHandler<BondListViewModel, GetListFilter, BondViewEntity, BondListQuery>(dbFactory, validation)
{
    protected override BondListQuery MapToQuery(GetListFilter filter)
        => mapperFactory.GetMapper<BondListViewMapper>().MapToQuery(filter);

    protected override List<BondListViewModel> MapToModel(List<BondViewEntity> views)
        => mapperFactory.GetMapper<BondListViewMapper>().MapToModel(views);
}

[Authorize]
public class GetListController(GetListHandler handler) : SharedController
{
    [HttpPost("Bond/Get/List")]
    [OpenApiOperation(
        operationId: "Bond.Get/List",
        summary: "Get List Bonds",
        description: "Get paginated list of own Bonds")]
    [OpenApiTags("Bond")]
    public async Task<PageDataResponse<BondListViewModel>> GetList([FromBody] GetListFilter filter, CancellationToken cancellationToken = default)
    {
        filter.UserId = User.FindFirstValue("sub")!;
        return await handler.Handle(filter, cancellationToken);
    }
}

public class BondListQuery : BaseSortQuery<BondViewEntity>
{
    public string UserId { get; set; } = null!;
    public GetListFilter Data { get; set; } = null!;

    public override Expression<Func<BondViewEntity, bool>> GetExpression()
    {
        var filter = base.GetExpression()
            .And(bond => bond.UserId == UserId);

        if (Data is null)
            return filter;

        if (Data.CurrencyId is not null)
            filter = filter.And(bond => bond.CurrencyId == Data.CurrencyId);

        if (Data.PaymentFrequencyId is not null)
            filter = filter.And(bond => bond.PaymentFrequencyId == Data.PaymentFrequencyId);

        if (Data.SectorId is not null)
            filter = filter.And(bond => bond.SectorId == Data.SectorId);

        if (Data.RatingId is not null)
            filter = filter.And(bond => bond.RatingId == Data.RatingId);

        if (!string.IsNullOrWhiteSpace(Data.FreeText))
            filter = filter.And(bond =>
                EF.Functions.ILike(bond.Ticker, $"%{Data.FreeText}%") ||
                EF.Functions.ILike(bond.Issuer!.Name, $"%{Data.FreeText}%"));

        return filter;
    }

    public override List<Expression<Func<BondViewEntity, object>>> GetIncludes()
        => [bond => bond.Issuer!, bond => bond.Sector!, bond => bond.Rating!, bond => bond.Currency!, bond => bond.PaymentFrequency!];
}
