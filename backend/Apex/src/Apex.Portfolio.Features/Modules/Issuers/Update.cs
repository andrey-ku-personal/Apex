using System.Security.Claims;
using Apex.Portfolio.Factories;
using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Portfolio.Features.Shared;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Core.Pagination.Expressions;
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
        RuleFor(x => x.Rating!.Id).GreaterThan(0).When(x => x.Rating is not null);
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
    [MapperIgnoreTarget(nameof(IssuerEntity.Rating))]
    [MapProperty([nameof(UpdateRequest.Sector), nameof(MetadataModel.Id)], [nameof(IssuerEntity.SectorId)])]
    [MapProperty([nameof(UpdateRequest.Rating), nameof(MetadataModel.Id)], [nameof(IssuerEntity.RatingId)])]
    public partial void MapToEntity(UpdateRequest request, IssuerEntity entity);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class UpdateHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation,
    GetHandler getHandler)
{
    public async Task<IssuerModel> Handle(IssuerQuery query, UpdateRequest request, CancellationToken cancellationToken)
    {
        await Validate(query, request, cancellationToken);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await db.BeginTransactionAsync(cancellationToken);

        var entity = await db.Set<IssuerEntity>()
            .ByQuery(query)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Issuer was not found {query.Id}");

        mapperFactory.GetMapper<IssuerUpdateMapper>().MapToEntity(request, entity);

        await db.CommitOrConflictAsync(typeof(IssuerEntity).Name, cancellationToken);

        return await getHandler.Handle(query, cancellationToken);
    }

    private async Task Validate(IssuerQuery query, UpdateRequest request, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Id < 1)
            errors["Id"] = ["'Id' must be greater than '0'."];

        if (string.IsNullOrWhiteSpace(query.UserId))
            errors["UserId"] = ["'UserId' must not be empty."];

        if (errors.Count > 0)
            throw new ValidationException(errors);

        await validation.ValidateAsync(request, cancellationToken);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        if (await db.Set<IssuerEntity>().AnyAsync(x => x.UserId == query.UserId && x.Name == request.Name && x.Id != query.Id, cancellationToken))
            throw new BadRequestException($"'{request.Name}' issuer already exists");
    }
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
        => await handler.Handle(new IssuerQuery { Id = id, UserId = User.FindFirstValue("sub")! }, request, cancellationToken);
}
