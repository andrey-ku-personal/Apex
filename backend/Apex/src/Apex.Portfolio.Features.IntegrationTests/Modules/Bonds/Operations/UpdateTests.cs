using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Bonds.Operations;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Operations;

[Collection(nameof(SeedFixture))]
public class UpdateTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    [Fact]
    public async Task Should_Update_Operation()
    {
        var userId = SeedFixture.FakeUserId();
        var bondTicker = (await Fixture.CreateBond(userId)).Ticker;

        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy, 10);
        var sell = await Fixture.CreateOperation(bondTicker, userId, OperationType.Sell, 5);

        var update = Faker.FakeOperation<UpdateRequest>(bondTicker, userId, sell.Type);
        update.UserId = userId;
        update.Date = sell.Date;
        update.Price = sell.Price;
        update.Commission = sell.Commission;
        update.Count = 3;

        var updated = await Fixture.UseServiceAsync<UpdateHandler, BondOperationModel>(svc =>
            svc.Handle(new BondOperationQuery { Id = sell.Id, UserId = userId }, update, CancellationToken.None));

        updated.Count.ShouldBe(3);
    }
}
