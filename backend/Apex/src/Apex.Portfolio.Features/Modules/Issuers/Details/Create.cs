using System.Security.Claims;
using Apex.Portfolio.Factories;
using Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using Riok.Mapperly.Abstractions;
using IssuerEntity = Apex.Portfolio.Domain.Entities.Issuer.Issuer;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Portfolio.Features.Modules.Issuers.Details;

public class CreateRequest : IssuerModel;

public class CreateRequestValidator : AbstractValidator<CreateRequest>
{
    public CreateRequestValidator()
    {
        RuleFor(x => x.Name).NotNull().NotEmpty().MaximumLength(128);
        RuleFor(x => x.Sector!.Id).GreaterThan(0).When(x => x.Sector is not null);
        RuleFor(x => x.Rating!.Id).GreaterThan(0).When(x => x.Rating is not null);
    }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class IssuerCreateMapper
{
#pragma warning disable RMG020
#pragma warning disable RMG012

    [MapperIgnoreTarget(nameof(IssuerEntity.Id))]
    [MapperIgnoreTarget(nameof(IssuerEntity.Sector))]
    [MapperIgnoreTarget(nameof(IssuerEntity.Rating))]
    [MapProperty([nameof(CreateRequest.Sector), nameof(InstrumentMetadataModel.Id)], [nameof(IssuerEntity.SectorId)])]
    [MapProperty([nameof(CreateRequest.Rating), nameof(InstrumentMetadataModel.Id)], [nameof(IssuerEntity.RatingId)])]
    public partial IssuerEntity MapToEntity(CreateRequest request);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class CreateHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation,
    GetHandler getHandler)
    : CreateHandler<IssuerModel, CreateRequest, IssuerEntity>(dbFactory, validation)
{
    protected override IssuerEntity MapToEntity(CreateRequest request)
        => mapperFactory.GetMapper<IssuerCreateMapper>().MapToEntity(request);

    protected override IssuerModel MapToModel(IssuerEntity entity)
        => mapperFactory.GetMapper<IssuerMapper>().MapToModel(entity);

    public override async Task<IssuerModel> Handle(CreateRequest request, CancellationToken cancellationToken)
    {
        var created = await base.Handle(request, cancellationToken);

        return await getHandler.Handle(new IssuerQuery { Id = created.Id, UserId = request.UserId }, cancellationToken);
    }

    protected override async Task Validate(CreateRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
            throw new ValidationException(new Dictionary<string, string[]> { ["UserId"] = ["'UserId' must not be empty."] });

        await Validation.ValidateAsync(request, cancellationToken);
    }
}

[Authorize]
public class CreateController(CreateHandler handler) : SharedController
{
    [HttpPost("Issuer/Create")]
    [OpenApiOperation(
        operationId: "Issuer.Create",
        summary: "Create Issuer",
        description: "Create new Issuer for the current user")]
    [OpenApiTags("Issuer")]
    public async Task<IssuerModel> Create([FromBody] CreateRequest request, CancellationToken cancellationToken = default)
    {
        request.UserId = User.FindFirstValue("sub")!;
        return await handler.Handle(request, cancellationToken);
    }
}
