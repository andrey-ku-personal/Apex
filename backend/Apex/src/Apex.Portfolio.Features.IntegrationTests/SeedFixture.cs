using Apex.Portfolio.Domain.Enums;
using IssuerFeatures = Apex.Portfolio.Features.Modules.Issuers;
using BondsIssuance = Apex.Portfolio.Features.Modules.Bonds.Issuance;
using BondsFaker = Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Issuance.Faker;
using OperationsFeatures = Apex.Portfolio.Features.Modules.Bonds.Operations;
using OperationsFaker = Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Operations.Faker;
using CouponsFeatures = Apex.Portfolio.Features.Modules.Bonds.Coupons;
using Apex.Portfolio.Features.Modules.Metadata;
using Microsoft.Extensions.DependencyInjection;

namespace Apex.Portfolio.Features.IntegrationTests;

[CollectionDefinition(nameof(SeedFixture))]
public class SeedFixtureCollection : ICollectionFixture<SeedFixture> { }

public class SeedFixture : SliceFixture
{
    public static string FakeUserId() => $"usr_{Guid.NewGuid():N}";

    public async Task<int> CreateAttribute(MetadataType type)
    {
        var model = new CreateRequest { Type = type, Name = $"ATTR_{Guid.NewGuid():N}" };

        var created = await UseServiceAsync<CreateHandler, MetadataModel>(
            svc => svc.Handle(model, CancellationToken.None));

        return created.Id;
    }

    public async Task<IssuerFeatures.IssuerModel> CreateIssuer(string? userId = null, int? sectorId = null, int? riskRatingId = null)
    {
        var user = userId ?? FakeUserId();

        var model = new IssuerFeatures.CreateRequest
        {
            Name = $"ISSUER_{Guid.NewGuid():N}",
            Sector = new MetadataModel { Id = sectorId ?? await CreateAttribute(MetadataType.Sector) },
            RiskRating = riskRatingId is null ? null : new MetadataModel { Id = riskRatingId.Value },
            UserId = user
        };

        return await UseServiceAsync<IssuerFeatures.CreateHandler, IssuerFeatures.IssuerModel>(
            svc => svc.Handle(model, CancellationToken.None));
    }

    public async Task<BondsIssuance.BondModel> CreateBond(string? userId = null)
    {
        var user = userId ?? FakeUserId();
        var currency = await CreateAttribute(MetadataType.Currency);
        var frequency = await CreateAttribute(MetadataType.PaymentFrequency);
        var issuer = await CreateIssuer(user);

        var model = BondsFaker.FakeModel<BondsIssuance.CreateRequest>(currency, frequency, issuer);
        model.UserId = user;

        return await UseServiceAsync<BondsIssuance.CreateHandler, BondsIssuance.BondModel>(svc =>
            svc.Handle(model, CancellationToken.None));
    }

    public async Task<List<BondsIssuance.BondModel>> SeedBonds(int count)
    {
        var user = FakeUserId();

        var created = new List<BondsIssuance.BondModel>();

        for (var i = 0; i < count; i++)
            created.Add(await CreateBond(user));

        return created;
    }

    public async Task<OperationsFeatures.BondOperationModel> CreateOperation(
        string bondTicker, string userId, OperationType type, int count = 10, DateTime? date = null)
    {
        var model = OperationsFaker.FakeOperation<OperationsFeatures.CreateRequest>(bondTicker, userId, type);

        if (date is not null)
            model.Date = date.Value;

        model.Count = count;

        return await UseServiceAsync<OperationsFeatures.CreateHandler, OperationsFeatures.BondOperationModel>(svc =>
            svc.Handle(model, CancellationToken.None));
    }

    public async Task ImportCoupons(string bondTicker, string userId, params (DateOnly Date, decimal Amount)[] coupons)
    {
        var rows = string.Join("\r\n", coupons
            .Select(coupon => $"{coupon.Date:dd.MM.yyyy};{coupon.Amount.ToString(System.Globalization.CultureInfo.InvariantCulture)}"));

        await ExecuteScopeAsync(async sp => await sp.GetRequiredService<CouponsFeatures.ImportHandler>()
            .Handle(bondTicker, new CouponsFeatures.ImportRequest { UserId = userId, Csv = $"Date;Coupon\r\n{rows}" }, CancellationToken.None));
    }
}
