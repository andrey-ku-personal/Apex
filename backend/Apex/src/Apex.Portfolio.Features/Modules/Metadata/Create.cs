using Apex.Portfolio.Domain.Entities.Metadata;
using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Factories;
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
using System.Text.Json.Serialization;

namespace Apex.Portfolio.Features.Modules.Metadata;

public class CreateRequest : MetadataModel
{
    [JsonIgnore]
    public int Priority { get; set; }
}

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
    {
        MetadataEntity entity = request.Type switch
        {
            MetadataType.Currency => new Currency { Name = request.Name },
            MetadataType.PaymentFrequency => new PaymentFrequency { Name = request.Name },
            MetadataType.Sector => new Sector { Name = request.Name },
            MetadataType.CreditRating => new CreditRating { Name = request.Name },
            MetadataType.SubSector => new SubSector { Name = request.Name },
            MetadataType.TrustRating => new TrustRating { Name = request.Name },
            MetadataType.LegalForm => new LegalForm { Name = request.Name },
            MetadataType.Broker => new Broker { Name = request.Name, Data = request.Data },
            _ => throw new BadRequestException($"Metadata type '{request.Type}' is not supported.")
        };

        entity.Priority = request.Priority;
        return entity;
    }
}

public class CreateHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation,
    GetHandler getHandler
) : CreateHandler<MetadataModel, CreateRequest, MetadataEntity>(dbFactory, validation)
{
    protected override MetadataEntity MapToEntity(CreateRequest request) => mapperFactory.GetMapper<MetadataCreateMapper>().MapToEntity(request);

    protected override async Task BeforeMap(EntitiesDbContext db, CreateRequest request, CancellationToken cancellationToken)
    {
        request.Priority = (await db.Set<MetadataEntity>()
            .Where(metadata => metadata.Type == request.Type)
            .MaxAsync(metadata => (int?)metadata.Priority, cancellationToken) ?? 0) + 1;
    }

    protected override async Task Validate(CreateRequest request, CancellationToken cancellationToken)
    {
        await base.Validate(request, cancellationToken);

        await using var db = await DbFactory.CreateDbContextAsync(cancellationToken);

        if (await db.Set<MetadataEntity>().AnyAsync(x => x.Name == request.Name && x.Type == request.Type, cancellationToken))
            throw new BadRequestException($"'{request.Name}' metadata already exists");
    }

    protected override Task<MetadataModel> GetResult(CreateRequest request, MetadataEntity entity, CancellationToken cancellationToken)
        => getHandler.Handle(entity.Id, cancellationToken);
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
