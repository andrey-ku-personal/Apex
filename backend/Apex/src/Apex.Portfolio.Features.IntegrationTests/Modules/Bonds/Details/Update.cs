using Apex.Portfolio.Features.Modules.Bonds.Details;
using IssuerModel = Apex.Portfolio.Features.Modules.Issuers.Details.IssuerModel;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Details;

[Collection(nameof(SeedFixture))]
public class UpdateTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    [Fact]
    public async Task Should_Throw_Not_Found_When_Update_Missing_Ticker()
    {
        var currencyId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Currency);
        var frequencyId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.PaymentFrequency);
        var userId = SliceFixture.FakeUserId();
        var issuer = await Fixture.CreateIssuer(userId);

        var model = Faker.FakeModel<UpdateRequest>(currencyId, frequencyId, issuer);
        model.UserId = userId;

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, BondModel>(svc =>
                svc.Handle(new BondQuery { Ticker = "MISSING_TICKER", UserId = SliceFixture.FakeUserId() }, model, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Update_Bond()
    {
        var created = await Fixture.CreateBond();

        var update = Faker.FakeModel<UpdateRequest>(created.CurrencyId, created.PaymentFrequencyId, created.Issuer!);
        update.Rate = 9.99m;

        var updated = await Fixture.UseServiceAsync<UpdateHandler, BondModel>(svc =>
            svc.Handle(new BondQuery { Ticker = created.Ticker, UserId = created.UserId }, update, CancellationToken.None));

        updated.Ticker.ShouldBe(created.Ticker);
    }

    [Fact]
    public async Task Should_Not_Change_Ticker()
    {
        var created = await Fixture.CreateBond();

        var update = Faker.FakeModel<UpdateRequest>(created.CurrencyId, created.PaymentFrequencyId, created.Issuer!);
        update.Ticker = $"HIJACK_{Guid.NewGuid():N}";
        update.UserId = created.UserId;

        var updated = await Fixture.UseServiceAsync<UpdateHandler, BondModel>(svc =>
            svc.Handle(new BondQuery { Ticker = created.Ticker, UserId = created.UserId }, update, CancellationToken.None));

        updated.Ticker.ShouldBe(created.Ticker);
    }

    [Fact]
    public async Task Should_Throw_When_Issuer_Missing_On_Update()
    {
        var created = await Fixture.CreateBond();

        var update = Faker.FakeModel<UpdateRequest>(created.CurrencyId, created.PaymentFrequencyId, new IssuerModel { Id = int.MaxValue });
        update.UserId = created.UserId;

        await Should.ThrowAsync<Microsoft.EntityFrameworkCore.DbUpdateException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, BondModel>(svc => svc.Handle(new BondQuery { Ticker = created.Ticker, UserId = created.UserId }, update, CancellationToken.None)));
    }
}
