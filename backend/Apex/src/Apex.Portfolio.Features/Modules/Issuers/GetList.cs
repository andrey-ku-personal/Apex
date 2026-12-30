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
using IssuerEntity = Apex.Portfolio.Domain.Entities.Issuer.Issuer;

namespace Apex.Portfolio.Features.Modules.Issuers;

public class GetListFilter : PageFilter
{
    [JsonIgnore]
    public string UserId { get; set; } = null!;
    public int? SectorId { get; set; }
    public int? RiskRatingId { get; set; }
}

public class GetListFilterValidator : AbstractValidator<GetListFilter>
{
    public GetListFilterValidator()
    {
        RuleFor(x => x.UserId).NotNull().NotEmpty().MaximumLength(64);
        RuleFor(x => x.SectorId).GreaterThan(0).When(x => x.SectorId.HasValue);
        RuleFor(x => x.RiskRatingId).GreaterThan(0).When(x => x.RiskRatingId.HasValue);
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThanOrEqualTo(0);
        RuleFor(x => x.FreeText).MaximumLength(128);
        RuleFor(x => x.SortBy).Must(SortableProperties.IsValid<IssuerListModel>)
            .WithMessage($"SortBy must be one of: {string.Join(", ", SortableProperties.For<IssuerListModel>())}");
    }
}

public class IssuerListModel
{
    [Sortable]
    public int Id { get; set; }

    [Sortable]
    public string Name { get; set; } = default!;
    public MetadataModel? Sector { get; set; }
    public MetadataModel? SubSector { get; set; }
    public MetadataModel? RiskRating { get; set; }
    public MetadataModel? TrustLevel { get; set; }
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

        if (Data.RiskRatingId is not null)
            filter = filter.And(issuer => issuer.RiskRatingId == Data.RiskRatingId);

        if (!string.IsNullOrWhiteSpace(Data.FreeText))
        {
            var pattern = Data.FreeText.ToLikePattern();
            filter = filter.And(issuer => EF.Functions.ILike(issuer.Name, pattern));
        }

        return filter;
    }

    public override List<Expression<Func<IssuerEntity, object>>> GetIncludes()
        => [issuer => issuer.Sector!, issuer => issuer.SubSector!, issuer => issuer.RiskRating!, issuer => issuer.TrustLevel!, issuer => issuer.LegalForm!];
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
    public async Task<PageDataResponse<IssuerListModel>> GetList([FromBody] GetListFilter filter, CancellationToken cancellationToken = default)
    {
        filter.UserId = UserId;
        return await handler.Handle(filter, cancellationToken);
    }
}
