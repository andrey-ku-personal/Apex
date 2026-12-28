using System.Linq.Expressions;
using System.Security.Claims;
using Apex.Portfolio.Factories;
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
using NSwag.Annotations;
using Riok.Mapperly.Abstractions;
using BondCouponEntity = Apex.Portfolio.Domain.Entities.Bond.BondCoupon;

namespace Apex.Portfolio.Features.Modules.Bonds.Coupons;

public class GetListFilter : PageFilter
{
    public string UserId { get; set; } = null!;
    public string BondTicker { get; set; } = null!;
}

public class GetListFilterValidator : AbstractValidator<GetListFilter>
{
    public GetListFilterValidator()
    {
        RuleFor(x => x.UserId).NotNull().NotEmpty().MaximumLength(64);
        RuleFor(x => x.BondTicker).NotNull().NotEmpty().MaximumLength(64);
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize);
    }
}

public class BondCouponListModel
{
    public string BondTicker { get; set; } = null!;
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class BondCouponListMapper
{
    public BondCouponListQuery MapToQuery(GetListFilter filter) => new()
    {
        UserId = filter.UserId,
        BondTicker = filter.BondTicker
    };

    public GetListFilter MapToFilter(ImportRequest request, string ticker) => new()
    {
        UserId = request.UserId,
        BondTicker = ticker,
        PageNumber = 0,
        PageSize = 0
    };

#pragma warning disable RMG020
#pragma warning disable RMG012

    public partial BondCouponListModel MapToModel(BondCouponEntity entity);

    public partial List<BondCouponListModel> MapToModel(List<BondCouponEntity> entities);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class GetListHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation)
    : GetListHandler<BondCouponListModel, GetListFilter, BondCouponEntity, BondCouponListQuery>(dbFactory, validation)
{
    protected override BondCouponListQuery MapToQuery(GetListFilter filter)
        => mapperFactory.GetMapper<BondCouponListMapper>().MapToQuery(filter);

    protected override List<BondCouponListModel> MapToModel(List<BondCouponEntity> entities)
        => mapperFactory.GetMapper<BondCouponListMapper>().MapToModel(entities);
}

[Authorize]
public class GetListController(GetListHandler handler) : SharedController
{
    [HttpPost("BondCoupon/Get/List")]
    [OpenApiOperation(
        operationId: "BondCoupon.Get/List",
        summary: "Get List BondCoupons",
        description: "Get coupon calendar rows of own bond, sortable by date")]
    [OpenApiTags("BondCoupon")]
    public async Task<PageDataResponse<BondCouponListModel>> GetList([FromBody] GetListFilter filter, CancellationToken cancellationToken = default)
    {
        filter.UserId = User.FindFirstValue("sub")!;
        return await handler.Handle(filter, cancellationToken);
    }
}

public class BondCouponListQuery : BaseSortQuery<BondCouponEntity>
{
    public string UserId { get; set; } = null!;
    public string BondTicker { get; set; } = null!;

    public BondCouponListQuery()
    {
        IsAscending = true;
    }

    public override Expression<Func<BondCouponEntity, bool>> GetExpression()
        => base.GetExpression()
            .And(coupon => coupon.UserId == UserId)
            .And(coupon => coupon.BondTicker == BondTicker);

    public override Expression<Func<BondCouponEntity, object>> GetSortingExpression()
        => x => x.Date;
}
