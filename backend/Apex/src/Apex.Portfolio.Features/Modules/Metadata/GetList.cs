using System.Linq.Expressions;
using System.Text.Json.Serialization;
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
using MetadataEntity = Apex.Portfolio.Domain.Abstractions.Metadata;

namespace Apex.Portfolio.Features.Modules.Metadata;

public class GetListFilter : PageFilter
{
    public new string SortBy { get; set; } = "Priority";
    public new bool IsAscending { get; set; } = true;

    public MetadataType? Type { get; set; }
}

public class GetListFilterValidator : AbstractValidator<GetListFilter>
{
    public GetListFilterValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize);
        RuleFor(x => x.FreeText).MaximumLength(128);
    }
}

public class MetadataListModel
{
    public int Id { get; set; }
    public MetadataType Type { get; set; }
    public string Name { get; set; } = default!;

    [JsonIgnore]
    public int Priority { get; set; }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class MetadataListMapper
{
    public MetadataListQuery MapToQuery(GetListFilter filter) => new()
    {
        Data = filter,
        SortBy = filter.SortBy,
        IsAscending = filter.IsAscending
    };

#pragma warning disable RMG020
#pragma warning disable RMG012

    public partial List<MetadataListModel> MapToModel(List<MetadataEntity> entities);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class MetadataListQuery : BaseSortQuery<MetadataEntity>
{
    public GetListFilter Data { get; set; } = null!;

    public override Expression<Func<MetadataEntity, bool>> GetExpression()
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
    : GetListHandler<MetadataListModel, GetListFilter, MetadataEntity, MetadataListQuery>(dbFactory, validation)
{
    protected override MetadataListQuery MapToQuery(GetListFilter filter) => mapperFactory.GetMapper<MetadataListMapper>().MapToQuery(filter);
    protected override List<MetadataListModel> MapToModel(List<MetadataEntity> entities) => mapperFactory.GetMapper<MetadataListMapper>().MapToModel(entities);
}

[Authorize]
public class GetListController(GetListHandler handler) : SharedController
{
    [HttpPost("Metadata/Get/List")]
    [OpenApiOperation(
        operationId: "Metadata.Get/List",
        summary: "Get List Metadata",
        description: "Get paginated list of Metadata (Currency, PaymentFrequency)")]
    [OpenApiTags("Metadata")]
    public async Task<PageDataResponse<MetadataListModel>> GetList([FromBody] GetListFilter filter, CancellationToken cancellationToken = default)
        => await handler.Handle(filter, cancellationToken);
}
