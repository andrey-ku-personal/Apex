using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Bonds.Issuance;
using Apex.Shared.Core.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Issuance;

[Collection(nameof(SeedFixture))]
public class DeleteTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    [Fact]
    public async Task Should_Delete_Bond_With_Operations_And_Coupons()
    {
        var userId = SeedFixture.FakeUserId();
        var created = await Fixture.CreateBond(userId);

        await Fixture.CreateOperation(created.Ticker, userId, OperationType.Buy, 10);
        await Fixture.ImportCoupons(created.Ticker, userId, (DateOnly.FromDateTime(System.DateTime.UtcNow.AddDays(-30)), 25.50m));

        await Delete(new BondQuery { Ticker = created.Ticker, UserId = userId });

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, BondModel>(svc =>
                svc.Handle(new BondQuery { Ticker = created.Ticker, UserId = userId }, CancellationToken.None)));
    }

    private Task Delete(BondQuery query) =>
        Fixture.ExecuteScopeAsync(async sp => await sp.GetRequiredService<DeleteHandler>()
            .Handle(query, CancellationToken.None));
}
