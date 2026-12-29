using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Bonds.Operations;
using Apex.Shared.Core.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Operations;

[Collection(nameof(SeedFixture))]
public class DeleteTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    [Fact]
    public async Task Should_Delete_Buy_Covered_By_Later_Sell()
    {
        var userId = SeedFixture.FakeUserId();
        var bondTicker = (await Fixture.CreateBond(userId)).Ticker;

        var buy = await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy, 10);
        await Fixture.CreateOperation(bondTicker, userId, OperationType.Sell, 5);

        await Delete(new BondOperationQuery { Id = buy.Id, UserId = userId });

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, BondOperationModel>(svc =>
                svc.Handle(new BondOperationQuery { Id = buy.Id, UserId = userId }, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Delete_Operation_To_Fix_Mistake()
    {
        var userId = SeedFixture.FakeUserId();
        var bondTicker = (await Fixture.CreateBond(userId)).Ticker;

        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy, 10);
        var sell = await Fixture.CreateOperation(bondTicker, userId, OperationType.Sell, 5);

        await Delete(new BondOperationQuery { Id = sell.Id, UserId = userId });

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, BondOperationModel>(svc =>
                svc.Handle(new BondOperationQuery { Id = sell.Id, UserId = userId }, CancellationToken.None)));
    }
    private Task Delete(BondOperationQuery query) =>
        Fixture.ExecuteScopeAsync(async sp => await sp.GetRequiredService<DeleteHandler>()
            .Handle(query, CancellationToken.None));

}
