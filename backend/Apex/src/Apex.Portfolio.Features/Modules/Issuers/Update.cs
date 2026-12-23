using Apex.Portfolio.Factories;
using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Core.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using Riok.Mapperly.Abstractions;
using IssuerEntity = Apex.Portfolio.Domain.Entities.Issuer.Issuer;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Portfolio.Features.Modules.Issuers;

public class UpdateRequest : IssuerModel;

public class UpdateRequestValidator : AbstractValidator<UpdateRequest>
{
    public UpdateRequestValidator()
    {
        RuleFor(x => x.Name).NotNull().NotEmpty().MaximumLength(128);
        RuleFor(x => x.Sector!.Id).GreaterThan(0).When(x => x.Sector is not null);
        RuleFor(x => x.SubSector!.Id).GreaterThan(0).When(x => x.SubSector is not null);
        RuleFor(x => x.CreditRating!.Id).GreaterThan(0).When(x => x.CreditRating is not null);
        RuleFor(x => x.TrustRating!.Id).GreaterThan(0).When(x => x.TrustRating is not null);
        RuleFor(x => x.LegalForm!.Id).GreaterThan(0).When(x => x.LegalForm is not null);
    }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class IssuerUpdateMapper
{
#pragma warning disable RMG020
#pragma warning disable RMG012

    [MapperIgnoreTarget(nameof(IssuerEntity.Id))]
    [MapperIgnoreTarget(nameof(IssuerEntity.UserId))]
    [MapperIgnoreTarget(nameof(IssuerEntity.Sector))]
    [MapperIgnoreTarget(nameof(IssuerEntity.SubSector))]
    [MapperIgnoreTarget(nameof(IssuerEntity.CreditRating))]
    [MapperIgnoreTarget(nameof(IssuerEntity.TrustRating))]
    [MapperIgnoreTarget(nameof(IssuerEntity.LegalForm))]
    [MapProperty([nameof(UpdateRequest.Sector), nameof(MetadataModel.Id)], [nameof(IssuerEntity.SectorId)])]
    [MapProperty([nameof(UpdateRequest.SubSector), nameof(MetadataModel.Id)], [nameof(IssuerEntity.SubSectorId)])]
    [MapProperty([nameof(UpdateRequest.CreditRating), nameof(MetadataModel.Id)], [nameof(IssuerEntity.CreditRatingId)])]
    [MapProperty([nameof(UpdateRequest.TrustRating), nameof(MetadataModel.Id)], [nameof(IssuerEntity.TrustRatingId)])]
    [MapProperty([nameof(UpdateRequest.LegalForm), nameof(MetadataModel.Id)], [nameof(IssuerEntity.LegalFormId)])]
    public partial void MapToEntity(UpdateRequest request, IssuerEntity entity);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class UpdateHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation,
    GetHandler getHandler
) : UpdateHandler<IssuerModel, UpdateRequest, IssuerEntity, IssuerQuery>(dbFactory, validation)
{
    protected override void MapToEntity(UpdateRequest request, IssuerEntity entity)
        => mapperFactory.GetMapper<IssuerUpdateMapper>().MapToEntity(request, entity);

    protected override IssuerModel MapToModel(IssuerEntity entity)
        => mapperFactory.GetMapper<IssuerMapper>().MapToModel(entity);

    protected override async Task Validate(IssuerQuery query, UpdateRequest request, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Id < 1)
            errors["Id"] = ["'Id' must be greater than '0'."];

        if (string.IsNullOrWhiteSpace(query.UserId))
            errors["UserId"] = ["'UserId' must not be empty."];

        if (errors.Count > 0)
            throw new ValidationException(errors);

        await Validation.ValidateAsync(request, cancellationToken);

        await using var db = await DbFactory.CreateDbContextAsync(cancellationToken);

        if (await db.Set<IssuerEntity>().AnyAsync(x => x.UserId == query.UserId && x.Name == request.Name && x.Id != query.Id, cancellationToken))
            throw new BadRequestException($"'{request.Name}' issuer already exists");
    }

    protected override Task<IssuerModel> GetResult(IssuerQuery query, CancellationToken cancellationToken)
        => getHandler.Handle(query, cancellationToken);
}

[Authorize]
public class UpdateController(UpdateHandler handler) : SharedController
{
    [HttpPut("Issuer/Update/{id:int}")]
    [OpenApiOperation(
        operationId: "Issuer.Update",
        summary: "Update Issuer",
        description: "Update own Issuer by id")]
    [OpenApiTags("Issuer")]
    public async Task<IssuerModel> Update([FromRoute] int id, [FromBody] UpdateRequest request, CancellationToken cancellationToken = default)
        => await handler.Handle(new IssuerQuery { Id = id, UserId = UserId }, request, cancellationToken);
}
