using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.IntegrationTests.Modules.InstrumentMetadata.Details.Services;
using Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using Apex.Shared.Core.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using BondsFaker = Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Details.Faker;
using BondsFeatures = Apex.Portfolio.Features.Modules.Bonds.Details;
using IssuersFaker = Apex.Portfolio.Features.IntegrationTests.Modules.Issuers.Details.Faker;
using IssuersFeatures = Apex.Portfolio.Features.Modules.Issuers.Details;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.InstrumentMetadata.Details;

[Collection(nameof(SeedFixture))]
public class DeleteTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    private readonly DataService _dataService = new(fixture);

    private Task Delete(int id) =>
        Fixture.ExecuteScopeAsync(async sp => await sp.GetRequiredService<DeleteHandler>()
            .Handle(id, CancellationToken.None));

    [Fact]
    public async Task Should_Throw_Not_Found_When_Delete_Missing_Id()
    {
        await Should.ThrowAsync<NotFoundException>(() => Delete(int.MaxValue));
    }

    [Fact]
    public async Task Should_Delete_Metadata()
    {
        var created = await _dataService.Create(MetadataType.PaymentFrequency);

        await Delete(created.Id);

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, InstrumentMetadataModel>(svc =>
                svc.Handle(created.Id, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Throw_When_Delete_Currency_Used_By_Bond()
    {
        var currency = await _dataService.Create(MetadataType.Currency);

        var user = SliceFixture.FakeUserId();
        var issuer = await Fixture.CreateIssuer(user);
        var frequency = await Fixture.CreateAttribute(MetadataType.PaymentFrequency);

        var model = BondsFaker.FakeModel<BondsFeatures.CreateRequest>(currency.Id, frequency, issuer);
        model.UserId = user;

        await Fixture.UseServiceAsync<BondsFeatures.CreateHandler, BondsFeatures.BondModel>(svc =>svc.Handle(model, CancellationToken.None));

        await Should.ThrowAsync<ConflictException>(() => Delete(currency.Id));
    }

    [Fact]
    public async Task Should_Throw_When_Delete_Sector_Used_By_Issuer()
    {
        var sectorId = await Fixture.CreateAttribute(MetadataType.Sector);

        var model = IssuersFaker.FakeModel<IssuersFeatures.CreateRequest>(null, new InstrumentMetadataModel { Id = sectorId });
        model.UserId = SliceFixture.FakeUserId();
        await Fixture.UseServiceAsync<IssuersFeatures.CreateHandler, IssuersFeatures.IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        await Should.ThrowAsync<ConflictException>(() => Delete(sectorId));
    }

    [Fact]
    public async Task Should_Throw_When_Delete_Rating_Used_By_Issuer()
    {
        var ratingId = await Fixture.CreateAttribute(MetadataType.Rating);

        var model = IssuersFaker.FakeModel<IssuersFeatures.CreateRequest>(new InstrumentMetadataModel { Id = ratingId });
        model.UserId = SliceFixture.FakeUserId();
        await Fixture.UseServiceAsync<IssuersFeatures.CreateHandler, IssuersFeatures.IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        await Should.ThrowAsync<ConflictException>(() => Delete(ratingId));
    }
}
