using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Bonds.Operations;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Operations;

[Collection(nameof(SeedFixture))]
public class CreateTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    [Fact]
    public async Task Should_Create_Buy_Operation()
    {
        var bondTicker = (await Fixture.CreateBond()).Ticker;
        var userId = SliceFixture.FakeUserId();

        var created = await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy, 10);

        created.Id.ShouldBeGreaterThan(0);
        created.BondTicker.ShouldBe(bondTicker);
        created.UserId.ShouldBe(userId);
        created.Type.ShouldBe(OperationType.Buy);
        created.Date.ShouldBeInRange(DateTime.UtcNow.AddYears(-2).AddMinutes(-5), DateTime.UtcNow.AddMinutes(1));

        var fetched = await Fixture.UseServiceAsync<GetHandler, BondOperationModel>(svc =>
            svc.Handle(new BondOperationQuery { Id = created.Id, UserId = userId }, CancellationToken.None));

        fetched.Count.ShouldBe(10);
        fetched.Date.ShouldBe(created.Date, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Should_Create_Sell_Within_Position()
    {
        var bondTicker = (await Fixture.CreateBond()).Ticker;
        var userId = SliceFixture.FakeUserId();

        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy, 10);
        var sell = await Fixture.CreateOperation(bondTicker, userId, OperationType.Sell, 5);

        sell.Id.ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task Should_Sell_Full_Position()
    {
        var bondTicker = (await Fixture.CreateBond()).Ticker;
        var userId = SliceFixture.FakeUserId();

        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy, 10);
        var sell = await Fixture.CreateOperation(bondTicker, userId, OperationType.Sell, 10);

        sell.Id.ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task Should_Throw_When_Bond_Missing()
    {
        var userId = SliceFixture.FakeUserId();

        var model = Faker.FakeOperation<CreateRequest>("MISSING_TICKER", userId, OperationType.Buy);

        await Should.ThrowAsync<DbUpdateException>(() =>
            Fixture.UseServiceAsync<CreateHandler, BondOperationModel>(svc =>
                svc.Handle(model, CancellationToken.None)));
    }

}
