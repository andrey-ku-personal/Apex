using System.Security.Claims;
using Apex.Portfolio.Factories;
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
using BondOperationEntity = Apex.Portfolio.Domain.Entities.Bond.BondOperation;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Portfolio.Features.Modules.Bonds.Operations;

public class UpdateRequest : BondOperationModel;

public class UpdateRequestValidator : AbstractValidator<UpdateRequest>
{
    public UpdateRequestValidator()
    {
        RuleFor(x => x.BondTicker).NotNull().NotEmpty().MaximumLength(64);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Date).NotEmpty()
            .LessThanOrEqualTo(_ => System.DateTime.UtcNow);
        RuleFor(x => x.Count).GreaterThan(0);
        RuleFor(x => x.Price).GreaterThan(0).PrecisionScale(18, 2, ignoreTrailingZeros: false);
        RuleFor(x => x.Commission).GreaterThanOrEqualTo(0).PrecisionScale(18, 2, ignoreTrailingZeros: false);
    }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class BondOperationUpdateMapper
{
#pragma warning disable RMG020
#pragma warning disable RMG012

    [MapperIgnoreTarget(nameof(BondOperationEntity.Id))]
    [MapperIgnoreTarget(nameof(BondOperationEntity.Bond))]
    public partial void MapToEntity(UpdateRequest request, BondOperationEntity entity);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class UpdateHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation)
{
    public async Task<BondOperationModel> Handle(BondOperationQuery query, UpdateRequest request, CancellationToken cancellationToken)
    {
        await Validate(query, request, cancellationToken);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await db.BeginTransactionAsync(cancellationToken);

        var entity = await db.Set<BondOperationEntity>()
            .ByQuery(query)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"BondOperation was not found {query.Id}");

        mapperFactory.GetMapper<BondOperationUpdateMapper>().MapToEntity(request, entity);

        await db.CommitOrConflictAsync(typeof(BondOperationEntity).Name, cancellationToken);

        return mapperFactory.GetMapper<BondOperationMapper>().MapToModel(entity);
    }

    private async Task Validate(BondOperationQuery query, UpdateRequest request, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Id < 1)
            errors["Id"] = ["'Id' must be greater than '0'."];

        if (string.IsNullOrWhiteSpace(query.UserId))
            errors["UserId"] = ["'UserId' must not be empty."];

        if (errors.Count > 0)
            throw new ValidationException(errors);

        await validation.ValidateAsync(request, cancellationToken);
    }
}

[Authorize]
public class UpdateController(UpdateHandler handler) : SharedController
{
    [HttpPut("BondOperation/Update/{id:int}")]
    [OpenApiOperation(
        operationId: "BondOperation.Update",
        summary: "Update BondOperation",
        description: "Update own operation by id")]
    [OpenApiTags("BondOperation")]
    public async Task<BondOperationModel> Update([FromRoute] int id, [FromBody] UpdateRequest request, CancellationToken cancellationToken = default)
    {
        request.UserId = User.FindFirstValue("sub")!;
        return await handler.Handle(new BondOperationQuery { Id = id, UserId = request.UserId }, request, cancellationToken);
    }
}
