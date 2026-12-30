using System.Linq.Expressions;
using System.Security.Claims;
using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Factories;
using Apex.Portfolio.Persistence;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Extensions;
using Apex.Shared.Core.Pagination;
using Apex.Shared.Core.Pagination.Expressions;
using Apex.Shared.Core.Pagination.Models;
using Apex.Shared.Core.Services;
using Apex.Shared.Models.Pagination;
using Apex.Portfolio.Features.Modules.Bonds.Operations;
using Apex.Portfolio.Features.Shared;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Riok.Mapperly.Abstractions;
using BondOperationEntity = Apex.Portfolio.Domain.Entities.Bond.BondOperation;

namespace Apex.Portfolio.Features.Modules.Bonds.Operations;

public class GetListFilter : PageFilter
{
    public string UserId { get; set; } = null!;
    public string? BondTicker { get; set; }
    public OperationType? Type { get; set; }
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
}

public class GetListFilterValidator : AbstractValidator<GetListFilter>
{
    public GetListFilterValidator()
    {
        RuleFor(x => x.UserId).NotNull().NotEmpty().MaximumLength(64);
        RuleFor(x => x.BondTicker).MaximumLength(64).When(x => !string.IsNullOrWhiteSpace(x.BondTicker));
        RuleFor(x => x.Type).IsInEnum().When(x => x.Type.HasValue);
        RuleFor(x => x.DateTo).GreaterThanOrEqualTo(x => x.DateFrom!.Value).When(x => x.DateFrom.HasValue && x.DateTo.HasValue);
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SortBy).Must(SortableProperties.IsValid<BondOperationListModel>)
            .WithMessage($"SortBy must be one of: {string.Join(", ", SortableProperties.For<BondOperationListModel>())}");
    }
}

public class BondOperationListModel
{
    [Sortable]
    public int Id { get; set; }

    [Sortable]
    public string BondTicker { get; set; } = null!;

    [Sortable]
    public OperationType Type { get; set; }

    [Sortable]
    public System.DateTime Date { get; set; }

    [Sortable]
    public int Count { get; set; }

    [Sortable]
    public decimal Price { get; set; }

    [Sortable]
    public decimal Commission { get; set; }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class BondOperationListMapper
{
    public BondOperationListQuery MapToQuery(GetListFilter filter) => new()
    {
        UserId = filter.UserId,
        Data = filter,
        SortBy = filter.SortBy,
        IsAscending = filter.IsAscending
    };

#pragma warning disable RMG020
#pragma warning disable RMG012

    public partial BondOperationListModel MapToModel(BondOperationEntity entity);

    public partial List<BondOperationListModel> MapToModel(List<BondOperationEntity> entities);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class GetListHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation)
    : GetListHandler<BondOperationListModel, GetListFilter, BondOperationEntity, BondOperationListQuery>(dbFactory, validation)
{
    protected override BondOperationListQuery MapToQuery(GetListFilter filter)
        => mapperFactory.GetMapper<BondOperationListMapper>().MapToQuery(filter);

    protected override List<BondOperationListModel> MapToModel(List<BondOperationEntity> entities)
        => mapperFactory.GetMapper<BondOperationListMapper>().MapToModel(entities);
}

[Authorize]
public class GetListController(GetListHandler handler) : SharedController
{
    [HttpPost("BondOperation/Get/List")]
    public async Task<PageDataResponse<BondOperationListModel>> GetList([FromBody] GetListFilter filter, CancellationToken cancellationToken = default)
    {
        filter.UserId = User.FindFirstValue("sub")!;
        return await handler.Handle(filter, cancellationToken);
    }
}

public class BondOperationListQuery : BaseSortQuery<BondOperationEntity>
{
    public string UserId { get; set; } = null!;
    public GetListFilter Data { get; set; } = null!;

    public override Expression<Func<BondOperationEntity, bool>> GetExpression()
    {
        var filter = base.GetExpression()
            .And(operation => operation.UserId == UserId);

        if (Data is null)
            return filter;

        if (Data.BondTicker is not null)
            filter = filter.And(operation => operation.BondTicker == Data.BondTicker);

        if (Data.Type is not null)
            filter = filter.And(operation => operation.Type == Data.Type);

        if (Data.DateFrom is not null)
        {
            var from = Data.DateFrom.Value.ToSpecifiedDateTime();
            filter = filter.And(operation => operation.Date >= from);
        }

        if (Data.DateTo is not null)
        {
            var to = Data.DateTo.Value.ToSpecifiedDateTime();
            filter = filter.And(operation => operation.Date <= to);
        }

        return filter;
    }
}
