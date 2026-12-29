using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.IntegrationTests.Modules.Metadata.Services;
using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Shared.Core.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using BondsFaker = Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Issuance.Faker;
using BondsIssuance = Apex.Portfolio.Features.Modules.Bonds.Issuance;
using IssuersFaker = Apex.Portfolio.Features.IntegrationTests.Modules.Issuers.Faker;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Metadata;

[Collection(nameof(SeedFixture))]
public class DeleteTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    private readonly DataService _dataService = new(fixture);

    [Fact]
    public async Task Should_Throw_Not_Found_When_Delete_Missing_Id()
    {
        await Should.ThrowAsync<NotFoundException>(() => Delete(int.MaxValue));
    }

    [Theory]
    [InlineData(MetadataType.PaymentFrequency)]
    [InlineData(MetadataType.Broker)]
    public async Task Should_Delete_Metadata(MetadataType type)
    {
        var created = await _dataService.Create(type);

        await Delete(created.Id);

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, MetadataModel>(svc =>
                svc.Handle(created.Id, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Throw_When_Delete_Currency_Used_By_Bond()
    {
        var currency = await _dataService.Create(MetadataType.Currency);

        var user = SeedFixture.FakeUserId();
        var issuer = await Fixture.CreateIssuer(user);
        var frequency = await Fixture.CreateAttribute(MetadataType.PaymentFrequency);

        var model = BondsFaker.FakeModel<BondsIssuance.CreateRequest>(currency.Id, frequency, issuer);
        model.UserId = user;

        await Fixture.UseServiceAsync<BondsIssuance.CreateHandler, BondsIssuance.BondModel>(svc =>svc.Handle(model, CancellationToken.None));

        await Should.ThrowAsync<ConflictException>(() => Delete(currency.Id));
    }

    [Fact]
    public async Task Should_Throw_When_Delete_Index_Currency_Used_By_Bond()
    {
        var indexCurrency = await _dataService.Create(MetadataType.Currency);
        var currency = await _dataService.Create(MetadataType.Currency);

        var user = SeedFixture.FakeUserId();
        var issuer = await Fixture.CreateIssuer(user);
        var frequency = await Fixture.CreateAttribute(MetadataType.PaymentFrequency);

        var model = BondsFaker.FakeModel<BondsIssuance.CreateRequest>(currency.Id, frequency, issuer);
        model.UserId = user;
        model.IndexCurrencyId = indexCurrency.Id;
        model.IndexCurrencyRate = 2.8508m;

        await Fixture.UseServiceAsync<BondsIssuance.CreateHandler, BondsIssuance.BondModel>(svc =>svc.Handle(model, CancellationToken.None));

        await Should.ThrowAsync<ConflictException>(() => Delete(indexCurrency.Id));
    }

    [Fact]
    public async Task Should_Throw_When_Delete_Sector_Used_By_Issuer()
    {
        var sectorId = await Fixture.CreateAttribute(MetadataType.Sector);

        var model = IssuersFaker.FakeModel<Features.Modules.Issuers.CreateRequest>(null, new MetadataModel { Id = sectorId });
        model.UserId = SeedFixture.FakeUserId();
        await Fixture.UseServiceAsync<Features.Modules.Issuers.CreateHandler, Features.Modules.Issuers.IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        await Should.ThrowAsync<ConflictException>(() => Delete(sectorId));
    }

    [Theory]
    [InlineData(MetadataType.SubSector)]
    [InlineData(MetadataType.RiskRating)]
    [InlineData(MetadataType.TrustLevel)]
    [InlineData(MetadataType.LegalForm)]
    public async Task Should_Throw_When_Delete_Metadata_Used_By_Issuer(MetadataType type)
    {
        var attributeId = await Fixture.CreateAttribute(type);

        var model = IssuersFaker.FakeModel<Features.Modules.Issuers.CreateRequest>();
        model.UserId = SeedFixture.FakeUserId();

        switch (type)
        {
            case MetadataType.SubSector:
                model.SubSector = new MetadataModel { Id = attributeId };
                break;
            case MetadataType.RiskRating:
                model.RiskRating = new MetadataModel { Id = attributeId };
                break;
            case MetadataType.TrustLevel:
                model.TrustLevel = new MetadataModel { Id = attributeId };
                break;
            case MetadataType.LegalForm:
                model.LegalForm = new MetadataModel { Id = attributeId };
                break;
        }

        await Fixture.UseServiceAsync<Features.Modules.Issuers.CreateHandler, Features.Modules.Issuers.IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        await Should.ThrowAsync<ConflictException>(() => Delete(attributeId));
    }

    private Task Delete(int id) =>
        Fixture.ExecuteScopeAsync(async sp => await sp.GetRequiredService<DeleteHandler>()
            .Handle(new MetadataQuery { Id = id }, CancellationToken.None));
}
