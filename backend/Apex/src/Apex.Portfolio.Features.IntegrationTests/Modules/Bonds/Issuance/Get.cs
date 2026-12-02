using System.Net;
using Apex.Portfolio.Features.Modules.Bonds.Issuance;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Issuance;

[Collection(nameof(SeedFixture))]
public class GetTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    [Fact]
    public async Task Should_Return_Bond_By_Ticker()
    {
        var created = await Fixture.CreateBond();

        var result = await Fixture.UseServiceAsync<GetHandler, BondModel>(svc =>
            svc.Handle(new BondQuery { Ticker = created.Ticker, UserId = created.UserId }, CancellationToken.None));

        result.ShouldNotBeNull();
        result.Ticker.ShouldBe(created.Ticker);
        result.Issuer.ShouldNotBeNull();
        result.Issuer.Id.ShouldBe(created.Issuer!.Id);
        result.Issuer.Name.ShouldBe(created.Issuer.Name);
        result.CurrencyId.ShouldBe(created.CurrencyId);
        result.PaymentFrequencyId.ShouldBe(created.PaymentFrequencyId);
        result.Rate.ShouldBe(created.Rate);
        result.IsRefinancingLinked.ShouldBe(created.IsRefinancingLinked);
    }

    [Fact]
    public async Task Should_Throw_Not_Found_For_Missing_Ticker()
    {
        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, BondModel>(svc =>
                svc.Handle(new BondQuery { Ticker = "MISSING_TICKER", UserId = SeedFixture.FakeUserId() }, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Throw_Not_Found_For_Foreign_User()
    {
        var created = await Fixture.CreateBond();

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, BondModel>(svc =>
                svc.Handle(new BondQuery { Ticker = created.Ticker, UserId = SeedFixture.FakeUserId() }, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Not_Expose_Delete_Endpoint()
    {
        var client = Fixture.CreateClient();

        var response = await client.DeleteAsync("api/v1/Bond/Delete/SOME_TICKER");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
