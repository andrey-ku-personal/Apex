using System.Linq.Expressions;
using System.Text.Json.Serialization;
using Apex.Portfolio.Factories;
using Apex.Portfolio.Features.Modules.Metadata;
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

namespace Apex.Portfolio.Features.Modules.Issuers;

public class GetListFilter : PageFilter
{
    [JsonIgnore]
    public string UserId { get; set; } = null!;
    public int? SectorId { get; set; }
    public int? CreditRatingId { get; set; }
}

public class GetListFilterValidator : AbstractValidator<GetListFilter>
{
    public GetListFilterValidator()
    {
        RuleFor(x => x.UserId).NotNull().NotEmpty().MaximumLength(64);
        RuleFor(x => x.SectorId).GreaterThan(0).When(x => x.SectorId.HasValue);
        RuleFor(x => x.CreditRatingId).GreaterThan(0).When(x => x.CreditRatingId.HasValue);
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize);
        RuleFor(x => x.FreeText).MaximumLength(128);
    }
}

public class IssuerListModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public MetadataModel? Sector { get; set; }
    public MetadataModel? SubSector { get; set; }
    public MetadataModel? CreditRating { get; set; }
    public MetadataModel? TrustRating { get; set; }
    public MetadataModel? LegalForm { get; set; }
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

        if (Data.CreditRatingId is not null)
            filter = filter.And(issuer => issuer.CreditRatingId == Data.CreditRatingId);

        if (!string.IsNullOrWhiteSpace(Data.FreeText))
            filter = filter.And(issuer => EF.Functions.ILike(issuer.Name, $"%{Data.FreeText}%"));

        return filter;
    }

    public override List<Expression<Func<IssuerEntity, object>>> GetIncludes()
        => [issuer => issuer.Sector!, issuer => issuer.SubSector!, issuer => issuer.CreditRating!, issuer => issuer.TrustRating!, issuer => issuer.LegalForm!];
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
        filter.UserId = UserId;
        return await handler.Handle(filter, cancellationToken);
    }
}
