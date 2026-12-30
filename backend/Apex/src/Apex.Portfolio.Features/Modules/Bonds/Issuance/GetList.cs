using System.Linq.Expressions;
using System.Text.Json.Serialization;
using Apex.Portfolio.Factories;
using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Portfolio.Features.Shared;
using Apex.Portfolio.Persistence;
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
using Riok.Mapperly.Abstractions;
using BondEntity = Apex.Portfolio.Domain.Entities.Bond.Bond;

namespace Apex.Portfolio.Features.Modules.Bonds.Issuance;

public class GetListFilter : PageFilter
{
    public GetListFilter()
    {
        SortBy = "Ticker";
    }

    [JsonIgnore]
    public string UserId { get; set; } = null!;
    public int? IssuerId { get; set; }
    public int? IndexCurrencyId { get; set; }
    public bool? IsRefinancingLinked { get; set; }
}

public class GetListFilterValidator : AbstractValidator<GetListFilter>
{
    public GetListFilterValidator()
    {
        RuleFor(x => x.UserId).NotNull().NotEmpty().MaximumLength(64);
        RuleFor(x => x.IssuerId).GreaterThan(0).When(x => x.IssuerId.HasValue);
        RuleFor(x => x.IndexCurrencyId).GreaterThan(0).When(x => x.IndexCurrencyId.HasValue);
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThanOrEqualTo(0);
        RuleFor(x => x.FreeText).MaximumLength(64);
        RuleFor(x => x.SortBy).Must(SortableProperties.IsValid<BondListViewModel>)
            .WithMessage($"SortBy must be one of: {string.Join(", ", SortableProperties.For<BondListViewModel>())}");
    }
}

public class IssuerRefModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
}

public class BondListViewModel
{
    [Sortable]
    public string Ticker { get; set; } = default!;
    public IssuerRefModel Issuer { get; set; } = null!;
    public MetadataModel? IndexCurrency { get; set; }

    [Sortable]
    public decimal ParPrice { get; set; }

    [Sortable]
    public decimal Rate { get; set; }

    [Sortable]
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

    public partial BondListViewModel MapToModel(BondEntity entity);

    public partial List<BondListViewModel> MapToModel(List<BondEntity> entities);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class BondListQuery : BaseSortQuery<BondEntity>
{
    public string UserId { get; set; } = null!;
    public GetListFilter Data { get; set; } = null!;

    public override Expression<Func<BondEntity, bool>> GetExpression()
    {
        var filter = base.GetExpression()
            .And(bond => bond.UserId == UserId);

        if (Data is null)
            return filter;

        if (Data.IssuerId is not null)
            filter = filter.And(bond => bond.IssuerId == Data.IssuerId);

        if (Data.IndexCurrencyId is not null)
            filter = filter.And(bond => bond.IndexCurrencyId == Data.IndexCurrencyId);

        if (Data.IsRefinancingLinked is not null)
            filter = filter.And(bond => bond.IsRefinancingLinked == Data.IsRefinancingLinked);

        if (!string.IsNullOrWhiteSpace(Data.FreeText))
        {
            var pattern = Data.FreeText.ToLikePattern();
            filter = filter.And(bond =>
                EF.Functions.ILike(bond.Ticker, pattern) ||
                EF.Functions.ILike(bond.Issuer!.Name, pattern));
        }

        return filter;
    }

    public override List<Expression<Func<BondEntity, object>>> GetIncludes()
        => [bond => bond.Issuer!, bond => bond.IndexCurrency!];
}

public class GetListHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation)
    : GetListHandler<BondListViewModel, GetListFilter, BondEntity, BondListQuery>(dbFactory, validation)
{
    protected override BondListQuery MapToQuery(GetListFilter filter)
        => mapperFactory.GetMapper<BondListViewMapper>().MapToQuery(filter);

    protected override List<BondListViewModel> MapToModel(List<BondEntity> entities)
        => mapperFactory.GetMapper<BondListViewMapper>().MapToModel(entities);
}

[Authorize]
public class GetListController(GetListHandler handler) : SharedController
{
    [HttpPost("Bond/Get/List")]
    public async Task<PageDataResponse<BondListViewModel>> GetList([FromBody] GetListFilter filter, CancellationToken cancellationToken = default)
    {
        filter.UserId = UserId;
        return await handler.Handle(filter, cancellationToken);
    }
}
