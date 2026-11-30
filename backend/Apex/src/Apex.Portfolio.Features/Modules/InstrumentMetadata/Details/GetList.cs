using System.Linq.Expressions;
using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Factories;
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
using InstrumentMetadataEntity = Apex.Portfolio.Domain.Abstractions.InstrumentMetadata;

namespace Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;

public class GetListFilter : PageFilter
{
    public MetadataType? Type { get; set; }
}

public class GetListFilterValidator : AbstractValidator<GetListFilter>
{
    public GetListFilterValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.FreeText).MaximumLength(128);
    }
}

public class InstrumentMetadataListModel
{
    public int Id { get; set; }
    public MetadataType Type { get; set; }
    public string Name { get; set; } = default!;
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class InstrumentMetadataListMapper
{
    public InstrumentMetadataListQuery MapToQuery(GetListFilter filter) => new()
    {
        Data = filter,
        SortBy = filter.SortBy,
        IsAscending = filter.IsAscending
    };

#pragma warning disable RMG020
#pragma warning disable RMG012

    public partial List<InstrumentMetadataListModel> MapToModel(List<InstrumentMetadataEntity> entities);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class InstrumentMetadataListQuery : BaseSortQuery<InstrumentMetadataEntity>
{
    public GetListFilter Data { get; set; } = null!;

    public override Expression<Func<InstrumentMetadataEntity, bool>> GetExpression()
    {
        var filter = base.GetExpression();

        if (Data is null)
            return filter;

        if (Data.Type is not null)
            filter = filter.And(metadata => metadata.Type == Data.Type);

        if (!string.IsNullOrWhiteSpace(Data.FreeText))
            filter = filter.And(metadata => metadata.Name.Contains(Data.FreeText));

        return filter;
    }
}

public class GetListHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation)
    : GetListHandler<InstrumentMetadataListModel, GetListFilter, InstrumentMetadataEntity, InstrumentMetadataListQuery>(dbFactory, validation)
{
    protected override InstrumentMetadataListQuery MapToQuery(GetListFilter filter)
        => mapperFactory.GetMapper<InstrumentMetadataListMapper>().MapToQuery(filter);

    protected override List<InstrumentMetadataListModel> MapToModel(List<InstrumentMetadataEntity> entities)
        => mapperFactory.GetMapper<InstrumentMetadataListMapper>().MapToModel(entities);
}

[Authorize]
public class GetListController(GetListHandler handler) : SharedController
{
    [HttpPost("InstrumentMetadata/Get/List")]
    [OpenApiOperation(
        operationId: "InstrumentMetadata.Get/List",
        summary: "Get List InstrumentMetadata",
        description: "Get paginated list of InstrumentMetadata (Currency, PaymentFrequency)")]
    [OpenApiTags("InstrumentMetadata")]
    public async Task<PageDataResponse<InstrumentMetadataListModel>> GetList([FromBody] GetListFilter filter, CancellationToken cancellationToken = default)
        => await handler.Handle(filter, cancellationToken);
}
