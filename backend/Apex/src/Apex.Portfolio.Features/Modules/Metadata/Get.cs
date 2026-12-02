using System.Linq.Expressions;
using Apex.Portfolio.Factories;
using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using MetadataEntity = Apex.Portfolio.Domain.Abstractions.Metadata;

namespace Apex.Portfolio.Features.Modules.Metadata;

public class GetHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory)
    : GetHandler<MetadataModel, MetadataEntity>(dbFactory)
{
    protected override BaseQuery<MetadataEntity> GetQuery(int id)
        => new MetadataQuery { Id = id };

    protected override MetadataModel MapToModel(MetadataEntity entity)
        => mapperFactory.GetMapper<MetadataMapper>().MapToModel(entity);
}

[Authorize]
public class GetController(GetHandler handler) : SharedController
{
    [HttpGet("Metadata/Get/{id:int}")]
    [OpenApiOperation(
        operationId: "Metadata.Get",
        summary: "Get Metadata",
        description: "Get Metadata by id")]
    [OpenApiTags("Metadata")]
    public async Task<MetadataModel> Get([FromRoute] int id, CancellationToken cancellationToken = default)
        => await handler.Handle(id, cancellationToken);
}

public class MetadataQuery : BaseQuery<MetadataEntity>
{
    public int Id { get; set; }

    public override Expression<Func<MetadataEntity, bool>> GetExpression()
        => metadata => metadata.Id == Id;
}
