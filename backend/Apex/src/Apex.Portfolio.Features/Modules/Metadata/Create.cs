using Apex.Portfolio.Domain.Entities.Metadata;
using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Factories;
using Apex.Portfolio.Features.Shared;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Core.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using MetadataEntity = Apex.Portfolio.Domain.Abstractions.Metadata;

namespace Apex.Portfolio.Features.Modules.Metadata;

public class CreateRequest : MetadataModel;

public class CreateRequestValidator : AbstractValidator<CreateRequest>
{
    public CreateRequestValidator()
    {
        RuleFor(x => x.Name).NotNull().NotEmpty().MaximumLength(128);
        RuleFor(x => x.Type).IsInEnum();
    }
}

public class MetadataCreateMapper
{
    public MetadataEntity MapToEntity(CreateRequest request)
        => request.Type switch
        {
            MetadataType.Currency => new Currency { Name = request.Name },
            MetadataType.PaymentFrequency => new PaymentFrequency { Name = request.Name },
            MetadataType.Sector => new Sector { Name = request.Name },
            MetadataType.Rating => new Rating { Name = request.Name },
            MetadataType.Market => new Market { Name = request.Name },
            _ => throw new BadRequestException($"Metadata type '{request.Type}' is not supported.")
        };
}

public class CreateHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation)
    : CreateHandler<MetadataModel, CreateRequest, MetadataEntity>(dbFactory, validation)
{
    public override async Task<MetadataModel> Handle(CreateRequest request, CancellationToken cancellationToken)
    {
        await Validate(request, cancellationToken);

        await using var db = await DbFactory.CreateDbContextAsync(cancellationToken);
        await db.BeginTransactionAsync(cancellationToken);

        var entity = MapToEntity(request);

        entity.Priority = (await db.Set<MetadataEntity>()
            .Where(metadata => metadata.Type == request.Type)
            .MaxAsync(metadata => (int?)metadata.Priority, cancellationToken) ?? 0) + 1;

        await db.Set<MetadataEntity>().AddAsync(entity, cancellationToken);

        await db.CommitOrConflictAsync(typeof(MetadataEntity).Name, cancellationToken);

        return MapToModel(entity);
    }

    protected override MetadataEntity MapToEntity(CreateRequest request)
        => mapperFactory.GetMapper<MetadataCreateMapper>().MapToEntity(request);

    protected override MetadataModel MapToModel(MetadataEntity entity)
        => mapperFactory.GetMapper<MetadataMapper>().MapToModel(entity);
}

[Authorize]
public class CreateController(CreateHandler handler) : SharedController
{
    [HttpPost("Metadata/Create")]
    [OpenApiOperation(
        operationId: "Metadata.Create",
        summary: "Create Metadata",
        description: "Create new Metadata (Currency or PaymentFrequency)")]
    [OpenApiTags("Metadata")]
    public async Task<MetadataModel> Create([FromBody] CreateRequest request, CancellationToken cancellationToken = default)
        => await handler.Handle(request, cancellationToken);
}
