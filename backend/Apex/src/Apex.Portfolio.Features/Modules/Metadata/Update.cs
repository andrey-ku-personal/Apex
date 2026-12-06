using Apex.Portfolio.Factories;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Core.Pagination;
using Apex.Shared.Core.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using MetadataEntity = Apex.Portfolio.Domain.Abstractions.Metadata;

namespace Apex.Portfolio.Features.Modules.Metadata;

public class UpdateRequest : MetadataModel;

public class UpdateRequestValidator : AbstractValidator<UpdateRequest>
{
    public UpdateRequestValidator()
    {
        RuleFor(x => x.Name).NotNull().NotEmpty().MaximumLength(128);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Priority).GreaterThan(0);
    }
}

public class MetadataUpdateMapper
{
    public MetadataEntity MapToEntity(UpdateRequest request, MetadataEntity entity)
    {
        if (entity.Type != request.Type)
            throw new BadRequestException($"Metadata type cannot be changed from '{entity.Type}' to '{request.Type}'.");

        entity.Name = request.Name;

        return entity;
    }
}

public class UpdateHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation)
    : UpdateHandler<MetadataModel, UpdateRequest, MetadataEntity>(dbFactory, validation)
{
    protected override BaseQuery<MetadataEntity> GetQuery(int id) => new MetadataQuery { Id = id };

    protected override void MapToEntity(UpdateRequest request, MetadataEntity entity)
        => mapperFactory.GetMapper<MetadataUpdateMapper>().MapToEntity(request, entity);

    protected override MetadataModel MapToModel(MetadataEntity entity)
        => mapperFactory.GetMapper<MetadataMapper>().MapToModel(entity);

    protected override async Task Validate(int id, UpdateRequest request, CancellationToken cancellationToken)
    {
        await base.Validate(id, request, cancellationToken);

        await using var db = await DbFactory.CreateDbContextAsync(cancellationToken);

        if (await db.Set<MetadataEntity>().AnyAsync(x => x.Name == request.Name && x.Type == request.Type && x.Id != id, cancellationToken))
            throw new BadRequestException($"'{request.Name}' metadata already exists");
    }
}

[Authorize]
public class UpdateController(UpdateHandler handler) : SharedController
{
    [HttpPut("Metadata/Update/{id:int}")]
    [OpenApiOperation(
        operationId: "Metadata.Update",
        summary: "Update Metadata",
        description: "Update Metadata name by id (Type is immutable)")]
    [OpenApiTags("Metadata")]
    public async Task<MetadataModel> Update([FromRoute] int id, [FromBody] UpdateRequest request, CancellationToken cancellationToken = default)
        => await handler.Handle(id, request, cancellationToken);
}
