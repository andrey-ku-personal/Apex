using Apex.Portfolio.Factories;
using Apex.Portfolio.Features.Modules.Issuers;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using Riok.Mapperly.Abstractions;
using BondEntity = Apex.Portfolio.Domain.Entities.Bond.Bond;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Portfolio.Features.Modules.Bonds.Issuance;

public class CreateRequest : BondModel;

public class CreateRequestValidator : AbstractValidator<CreateRequest>
{
    public CreateRequestValidator()
    {
        RuleFor(x => x.Ticker).NotNull().NotEmpty().MaximumLength(64);
        RuleFor(x => x.Issuer).NotNull();
        RuleFor(x => x.Issuer!.Id).GreaterThan(0).When(x => x.Issuer is not null);
        RuleFor(x => x.CurrencyId).GreaterThan(0);
        RuleFor(x => x.PaymentFrequencyId).GreaterThan(0);
        RuleFor(x => x.IndexCurrencyId).GreaterThan(0).When(x => x.IndexCurrencyId.HasValue);
        RuleFor(x => x.IndexCurrencyRate)
            .GreaterThan(0)
            .PrecisionScale(9, 4, ignoreTrailingZeros: false)
            .When(x => x.IndexCurrencyRate.HasValue);
        RuleFor(x => x.IndexCurrencyRate).NotNull().When(x => x.IndexCurrencyId.HasValue);
        RuleFor(x => x.IndexCurrencyId).NotNull().When(x => x.IndexCurrencyRate.HasValue);
        RuleFor(x => x.PaymentDay).InclusiveBetween(1, 31);
        RuleFor(x => x.Rate).GreaterThanOrEqualTo(0).PrecisionScale(9, 4, ignoreTrailingZeros: false);
        RuleFor(x => x.ParPrice).GreaterThan(0).PrecisionScale(18, 2, ignoreTrailingZeros: false);
        RuleFor(x => x.MaturityDate).GreaterThan(x => x.PlacementDate);
    }
}

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByName, EnumMappingIgnoreCase = true)]
public partial class BondCreateMapper
{
#pragma warning disable RMG020
#pragma warning disable RMG012

    [MapProperty([nameof(CreateRequest.Issuer), nameof(IssuerModel.Id)], [nameof(BondEntity.IssuerId)])]
    [MapperIgnoreTarget(nameof(BondEntity.Issuer))]
    public partial BondEntity MapToEntity(CreateRequest request);

#pragma warning restore RMG020
#pragma warning restore RMG012
}

public class CreateHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation,
    GetHandler getHandler)
    : CreateHandler<BondModel, CreateRequest, BondEntity>(dbFactory, validation)
{
    protected override BondEntity MapToEntity(CreateRequest request)
        => mapperFactory.GetMapper<BondCreateMapper>().MapToEntity(request);

    protected override async Task Validate(CreateRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
            throw new ValidationException(new Dictionary<string, string[]>
            { ["UserId"] = ["'UserId' must not be empty."] });

        await Validation.ValidateAsync(request, cancellationToken);
    }

    protected override Task<BondModel> GetResult(CreateRequest request, BondEntity entity, CancellationToken cancellationToken)
        => getHandler.Handle(new BondQuery { Ticker = entity.Ticker, UserId = entity.UserId }, cancellationToken);
}

[Authorize]
public class CreateController(CreateHandler handler) : SharedController
{
    [HttpPost("Bond/Create")]
    [OpenApiOperation(
        operationId: "Bond.Create",
        summary: "Create Bond",
        description: "Create new Bond for the current user")]
    [OpenApiTags("Bond")]
    public async Task<BondModel> Create([FromBody] CreateRequest request, CancellationToken cancellationToken = default)
    {
        request.UserId = UserId;
        return await handler.Handle(request, cancellationToken);
    }
}
