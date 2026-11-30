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
using IssuerEntity = Apex.Portfolio.Domain.Entities.Issuer.Issuer;

namespace Apex.Portfolio.Features.Modules.Issuers.Details;

public class GetListFilter : PageFilter
{
    public string UserId { get; set; } = null!;
    public int? SectorId { get; set; }
    public int? RatingId { get; set; }
}

public class GetListFilterValidator : AbstractValidator<GetListFilter>
{
    public GetListFilterValidator()
    {
        RuleFor(x => x.UserId).NotNull().NotEmpty().MaximumLength(64);
        RuleFor(x => x.SectorId).GreaterThan(0).When(x => x.SectorId.HasValue);
        RuleFor(x => x.RatingId).GreaterThan(0).When(x => x.RatingId.HasValue);
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.FreeText).MaximumLength(128);
    }
}

public class IssuerListModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public InstrumentMetadataModel? Sector { get; set; }
    public InstrumentMetadataModel? Rating { get; set; }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class IssuerListMapper
{
    public IssuerListQuery MapToQuery(GetListFilter filter) => new()
    {
        UserId = filter.UserId,
        Data = filter,
        SortBy = filter.SortBy,
        IsAscending = filter.IsAscending
    };

#pragma warning disable RMG020
#pragma warning disable RMG012

    public partial IssuerListModel MapToModel(IssuerEntity entity);

    public partial List<IssuerListModel> MapToModel(List<IssuerEntity> entities);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class IssuerListQuery : BaseSortQuery<IssuerEntity>
{
    public string UserId { get; set; } = null!;
    public GetListFilter Data { get; set; } = null!;

    public override Expression<Func<IssuerEntity, bool>> GetExpression()
    {
        var filter = base.GetExpression()
            .And(issuer => issuer.UserId == UserId);

        if (Data is null)
            return filter;

        if (Data.SectorId is not null)
            filter = filter.And(issuer => issuer.SectorId == Data.SectorId);

        if (Data.RatingId is not null)
            filter = filter.And(issuer => issuer.RatingId == Data.RatingId);

        if (!string.IsNullOrWhiteSpace(Data.FreeText))
            filter = filter.And(issuer => EF.Functions.ILike(issuer.Name, $"%{Data.FreeText}%"));

        return filter;
    }

    public override List<Expression<Func<IssuerEntity, object>>> GetIncludes()
        => [issuer => issuer.Sector!, issuer => issuer.Rating!];
}

public class GetListHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation)
    : GetListHandler<IssuerListModel, GetListFilter, IssuerEntity, IssuerListQuery>(dbFactory, validation)
{
    protected override IssuerListQuery MapToQuery(GetListFilter filter)
        => mapperFactory.GetMapper<IssuerListMapper>().MapToQuery(filter);

    protected override List<IssuerListModel> MapToModel(List<IssuerEntity> entities)
        => mapperFactory.GetMapper<IssuerListMapper>().MapToModel(entities);
}

[Authorize]
public class GetListController(GetListHandler handler) : SharedController
{
    [HttpPost("Issuer/Get/List")]
    [OpenApiOperation(
        operationId: "Issuer.Get/List",
        summary: "Get List Issuers",
        description: "Get paginated list of own Issuers")]
    [OpenApiTags("Issuer")]
    public async Task<PageDataResponse<IssuerListModel>> GetList([FromBody] GetListFilter filter, CancellationToken cancellationToken = default)
    {
        filter.UserId = User.FindFirstValue("sub")!;
        return await handler.Handle(filter, cancellationToken);
    }
}
