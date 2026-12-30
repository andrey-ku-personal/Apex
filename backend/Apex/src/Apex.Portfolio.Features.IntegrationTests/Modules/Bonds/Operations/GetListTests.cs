using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Bonds.Operations;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Models.Pagination;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Operations;

[Collection(nameof(SeedFixture))]
public class GetListTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    [Fact]
    public async Task Should_List_Only_Own_Operations()
    {
        var owner = SeedFixture.FakeUserId();
        var stranger = SeedFixture.FakeUserId();
        var ownBond = await Fixture.CreateBond(owner);
        var strangerBond = await Fixture.CreateBond(stranger);

        var first = await Fixture.CreateOperation(ownBond.Ticker, owner, OperationType.Buy);
        var second = await Fixture.CreateOperation(ownBond.Ticker, owner, OperationType.Sell);
        await Fixture.CreateOperation(strangerBond.Ticker, stranger, OperationType.Buy);

        var page = await List(Filter(owner));

        page.TotalCount.ShouldBe(2);
        page.Data.ShouldContain(x => x.Id == first.Id);
        page.Data.ShouldContain(x => x.Id == second.Id);
    }

    [Fact]
    public async Task Should_Filter_By_Type()
    {
        var userId = SeedFixture.FakeUserId();
        var bondTicker = (await Fixture.CreateBond(userId)).Ticker;

        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy);
        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy);
        await Fixture.CreateOperation(bondTicker, userId, OperationType.Sell);

        var filter = Filter(userId);
        filter.Type = OperationType.Buy;

        var buys = await List(filter);

        buys.TotalCount.ShouldBe(2);
        buys.Data.ShouldAllBe(x => x.Type == OperationType.Buy);
    }

    [Fact]
    public async Task Should_Filter_By_Bond_Ticker()
    {
        var userId = SeedFixture.FakeUserId();
        var wanted = (await Fixture.CreateBond(userId)).Ticker;
        var other = (await Fixture.CreateBond(userId)).Ticker;

        await Fixture.CreateOperation(wanted, userId, OperationType.Buy);
        await Fixture.CreateOperation(other, userId, OperationType.Buy);

        var filter = Filter(userId);
        filter.BondTicker = wanted;

        var page = await List(filter);

        page.TotalCount.ShouldBe(1);
        page.Data.ShouldAllBe(x => x.BondTicker == wanted);
    }

    [Fact]
    public async Task Should_Filter_By_Date_Range()
    {
        var userId = SeedFixture.FakeUserId();
        var bondTicker = (await Fixture.CreateBond(userId)).Ticker;

        var middle = DateTime.SpecifyKind(DateTime.UtcNow.Date.AddDays(-Random.Shared.Next(30, 300)), DateTimeKind.Utc);

        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy, 10, middle.AddDays(-10));
        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy, 10, middle.AddHours(1));
        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy, 10, middle.AddDays(10));

        var filter = Filter(userId);
        filter.DateFrom = DateOnly.FromDateTime(middle);
        filter.DateTo = DateOnly.FromDateTime(middle).AddDays(1);

        var page = await List(filter);

        page.TotalCount.ShouldBe(1);
    }

    [Fact]
    public async Task Should_Paginate_Operations()
    {
        var userId = SeedFixture.FakeUserId();
        var bondTicker = (await Fixture.CreateBond(userId)).Ticker;

        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy);
        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy);
        await Fixture.CreateOperation(bondTicker, userId, OperationType.Buy);

        var filter = Filter(userId);
        filter.PageSize = 2;

        var page = await List(filter);

        page.TotalCount.ShouldBe(3);
        page.Data.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Should_Throw_When_PageSize_Negative()
    {
        var filter = Filter(SeedFixture.FakeUserId());
        filter.PageSize = -1;

        await Should.ThrowAsync<ValidationException>(() => List(filter));
    }

    private static GetListFilter Filter(string userId) => new()
    {
        UserId = userId,
        PageNumber = 0,
        PageSize = 10,
        SortBy = "Date",
        IsAscending = true
    };

    private Task<PageDataResponse<BondOperationListModel>> List(GetListFilter filter) =>
        Fixture.UseServiceAsync<GetListHandler, PageDataResponse<BondOperationListModel>>(svc =>
            svc.Handle(filter, CancellationToken.None));

}
