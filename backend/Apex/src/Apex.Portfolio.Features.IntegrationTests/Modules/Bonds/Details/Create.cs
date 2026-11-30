using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Bonds.Details;
using IssuerModel = Apex.Portfolio.Features.Modules.Issuers.Details.IssuerModel;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Details;

[Collection(nameof(SeedFixture))]
public class CreateTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    [Fact]
    public async Task Should_Create_Bond()
    {
        var created = await Fixture.CreateBond();

        created.Ticker.ShouldNotBeEmpty();
        created.Issuer.ShouldNotBeNull();
        (await Fixture.UseServiceAsync<GetHandler, BondModel>(svc =>
            svc.Handle(new BondQuery { Ticker = created.Ticker, UserId = created.UserId }, CancellationToken.None)))
            .Ticker.ShouldBe(created.Ticker);
    }

    [Fact]
    public async Task Should_Throw_When_Currency_Missing()
    {
        var frequencyId = await Fixture.CreateAttribute(MetadataType.PaymentFrequency);
        var userId = SliceFixture.FakeUserId();
        var issuer = await Fixture.CreateIssuer(userId);

        var model = Faker.FakeModel<CreateRequest>(int.MaxValue, frequencyId, issuer);
        model.UserId = userId;

        await Should.ThrowAsync<DbUpdateException>(() =>
            Fixture.UseServiceAsync<CreateHandler, BondModel>(svc => svc.Handle(model, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Throw_When_Payment_Frequency_Missing()
    {
        var currencyId = await Fixture.CreateAttribute(MetadataType.Currency);
        var userId = SliceFixture.FakeUserId();
        var issuer = await Fixture.CreateIssuer(userId);

        var model = Faker.FakeModel<CreateRequest>(currencyId, int.MaxValue, issuer);
        model.UserId = userId;

        await Should.ThrowAsync<DbUpdateException>(() =>
            Fixture.UseServiceAsync<CreateHandler, BondModel>(svc => svc.Handle(model, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Throw_When_Issuer_Missing()
    {
        var currencyId = await Fixture.CreateAttribute(MetadataType.Currency);
        var frequencyId = await Fixture.CreateAttribute(MetadataType.PaymentFrequency);

        var model = Faker.FakeModel<CreateRequest>(currencyId, frequencyId, new IssuerModel { Id = int.MaxValue });
        model.UserId = SliceFixture.FakeUserId();

        await Should.ThrowAsync<DbUpdateException>(() =>
            Fixture.UseServiceAsync<CreateHandler, BondModel>(svc => svc.Handle(model, CancellationToken.None)));
    }
}
