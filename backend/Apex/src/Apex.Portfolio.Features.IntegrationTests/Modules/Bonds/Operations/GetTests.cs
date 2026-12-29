using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Bonds.Operations;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Operations;

[Collection(nameof(SeedFixture))]
public class GetTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    [Fact]
    public async Task Should_Get_Operation_By_Id()
    {
        var userId = SeedFixture.FakeUserId();
        var bondTicker = (await Fixture.CreateBond(userId)).Ticker;

        var created = await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy, 10);

        var result = await Fixture.UseServiceAsync<GetHandler, BondOperationModel>(svc =>
            svc.Handle(new BondOperationQuery { Id = created.Id, UserId = userId }, CancellationToken.None));

        result.ShouldNotBeNull();
        result.BondTicker.ShouldBe(created.BondTicker);
        result.Type.ShouldBe(created.Type);
        result.Date.ShouldBe(created.Date, TimeSpan.FromMilliseconds(1));
        result.Count.ShouldBe(created.Count);
        result.Price.ShouldBe(created.Price);
        result.Commission.ShouldBe(created.Commission);
    }

    [Fact]
    public async Task Should_Not_See_Operation_Of_Another_User()
    {
        var owner = SeedFixture.FakeUserId();
        var stranger = SeedFixture.FakeUserId();
        var bondTicker = (await Fixture.CreateBond(owner)).Ticker;

        var created = await Fixture.CreateOperation(bondTicker, owner, OperationType.Buy, 10);

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, BondOperationModel>(svc =>
                svc.Handle(new BondOperationQuery { Id = created.Id, UserId = stranger }, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Throw_Not_Found_For_Missing_Operation()
    {
        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, BondOperationModel>(svc =>
                svc.Handle(new BondOperationQuery { Id = int.MaxValue, UserId = SeedFixture.FakeUserId() }, CancellationToken.None)));
    }

}
