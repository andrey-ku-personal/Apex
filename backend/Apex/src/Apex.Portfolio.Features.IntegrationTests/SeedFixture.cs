using Apex.Portfolio.Domain.Enums;
using InstrumentMetadataFeatures = Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using IssuerFeatures = Apex.Portfolio.Features.Modules.Issuers.Details;
using BondsFeatures = Apex.Portfolio.Features.Modules.Bonds.Details;
using BondsFaker = Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Details.Faker;
using OperationsFeatures = Apex.Portfolio.Features.Modules.Bonds.Operations;
using OperationsFaker = Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Operations.Faker;

namespace Apex.Portfolio.Features.IntegrationTests;

[CollectionDefinition(nameof(SeedFixture))]
public class SeedFixtureCollection : ICollectionFixture<SeedFixture> { }

public class SeedFixture : SliceFixture
{
    public static string FakeUserId() => $"usr_{Guid.NewGuid():N}";

    public async Task<int> CreateAttribute(MetadataType type)
    {
        var model = new InstrumentMetadataFeatures.CreateRequest { Type = type, Name = $"ATTR_{Guid.NewGuid():N}" };

        var created = await UseServiceAsync<InstrumentMetadataFeatures.CreateHandler, InstrumentMetadataFeatures.InstrumentMetadataModel>(
            svc => svc.Handle(model, CancellationToken.None));

        return created.Id;
    }

    public async Task<IssuerFeatures.IssuerModel> CreateIssuer(string? userId = null, int? sectorId = null, int? ratingId = null)
    {
        var user = userId ?? FakeUserId();

        var model = new IssuerFeatures.CreateRequest
        {
            Name = $"ISSUER_{Guid.NewGuid():N}",
            Sector = new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = sectorId ?? await CreateAttribute(MetadataType.Sector) },
            Rating = ratingId is null ? null : new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = ratingId.Value },
            UserId = user
        };

        return await UseServiceAsync<IssuerFeatures.CreateHandler, IssuerFeatures.IssuerModel>(
            svc => svc.Handle(model, CancellationToken.None));
    }

    public async Task<BondsFeatures.BondModel> CreateBond(string? userId = null)
    {
        var user = userId ?? FakeUserId();
        var currency = await CreateAttribute(MetadataType.Currency);
        var frequency = await CreateAttribute(MetadataType.PaymentFrequency);
        var issuer = await CreateIssuer(user);

        var model = BondsFaker.FakeModel<BondsFeatures.CreateRequest>(currency, frequency, issuer);
        model.UserId = user;

        return await UseServiceAsync<BondsFeatures.CreateHandler, BondsFeatures.BondModel>(svc =>
            svc.Handle(model, CancellationToken.None));
    }

    public async Task<List<BondsFeatures.BondModel>> SeedBonds(int count)
    {
        var user = FakeUserId();

        var created = new List<BondsFeatures.BondModel>();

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
}
