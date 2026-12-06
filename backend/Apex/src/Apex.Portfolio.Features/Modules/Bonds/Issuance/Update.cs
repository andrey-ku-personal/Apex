using System.Security.Claims;
using Apex.Portfolio.Factories;
using Apex.Portfolio.Features.Modules.Issuers;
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
using BondEntity = Apex.Portfolio.Domain.Entities.Bond.Bond;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Portfolio.Features.Modules.Bonds.Issuance;

public class UpdateRequest : BondModel;

public class UpdateRequestValidator : AbstractValidator<UpdateRequest>
{
    public UpdateRequestValidator()
    {
        RuleFor(x => x.Ticker).NotNull().NotEmpty().MaximumLength(64);
        RuleFor(x => x.Issuer).NotNull();
        RuleFor(x => x.Issuer!.Id).GreaterThan(0).When(x => x.Issuer is not null);
        RuleFor(x => x.CurrencyId).GreaterThan(0);
        RuleFor(x => x.PaymentFrequencyId).GreaterThan(0);
        RuleFor(x => x.PaymentDay).InclusiveBetween(1, 31);
        RuleFor(x => x.Rate).GreaterThanOrEqualTo(0).PrecisionScale(9, 4, ignoreTrailingZeros: false);
        RuleFor(x => x.ParPrice).GreaterThan(0).PrecisionScale(18, 2, ignoreTrailingZeros: false);
        RuleFor(x => x.MaturityDate).GreaterThan(x => x.PlacementDate);
    }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class BondUpdateMapper
{
#pragma warning disable RMG020
#pragma warning disable RMG012

    [MapProperty([nameof(UpdateRequest.Issuer), nameof(IssuerModel.Id)], [nameof(BondEntity.IssuerId)])]
    [MapperIgnoreTarget(nameof(BondEntity.Ticker))]
    [MapperIgnoreTarget(nameof(BondEntity.UserId))]
    [MapperIgnoreTarget(nameof(BondEntity.Issuer))]
    public partial void MapToEntity(UpdateRequest request, BondEntity entity);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class UpdateHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation,
    GetHandler getHandler)
{
    public async Task<BondModel> Handle(BondQuery query, UpdateRequest request, CancellationToken cancellationToken)
    {
        await Validate(query, request, cancellationToken);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await db.BeginTransactionAsync(cancellationToken);

        var entity = await db.Set<BondEntity>()
            .ByQuery(query)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Bond was not found {query.Ticker}");

        mapperFactory.GetMapper<BondUpdateMapper>().MapToEntity(request, entity);

        await db.CommitOrConflictAsync(typeof(BondEntity).Name, cancellationToken);

        return await getHandler.Handle(query, cancellationToken);
    }

    private async Task Validate(BondQuery query, UpdateRequest request, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(query.Ticker))
            errors["Ticker"] = ["'Ticker' must not be empty."];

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
    [HttpPut("Bond/Update/{ticker}")]
    [OpenApiOperation(
        operationId: "Bond.Update",
        summary: "Update Bond",
        description: "Update own Bond by ticker")]
    [OpenApiTags("Bond")]
    public async Task<BondModel> Update([FromRoute] string ticker, [FromBody] UpdateRequest request, CancellationToken cancellationToken = default)
        => await handler.Handle(new BondQuery { Ticker = ticker, UserId = User.FindFirstValue("sub")! }, request, cancellationToken);
}
