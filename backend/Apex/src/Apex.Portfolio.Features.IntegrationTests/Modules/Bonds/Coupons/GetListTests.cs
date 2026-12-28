using Apex.Portfolio.Features.Modules.Bonds.Coupons;
using Apex.Shared.Models.Pagination;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Coupons;

[Collection(nameof(SeedFixture))]
public class GetListTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    [Fact]
    public async Task Should_Return_Only_Own_Bond_Rows_Ordered_By_Date()
    {
        var bond = await Fixture.CreateBond();
        var other = await Fixture.CreateBond();

        await Fixture.ImportCoupons(
            bond.Ticker,
            bond.UserId,
            (new DateOnly(2027, 6, 1), 1m),
            (new DateOnly(2027, 1, 1), 2m));

        await Fixture.ImportCoupons(other.Ticker, other.UserId, (new DateOnly(2027, 2, 1), 3m));

        var list = await GetList(bond.Ticker, bond.UserId);

        list.TotalCount.ShouldBe(2);
        list.Data.Select(row => row.Date).ShouldBe([new DateOnly(2027, 1, 1), new DateOnly(2027, 6, 1)], true);
    }

    private Task<PageDataResponse<BondCouponListModel>> GetList(string ticker, string userId) =>
        Fixture.UseServiceAsync<GetListHandler, PageDataResponse<BondCouponListModel>>(svc =>
            svc.Handle(new GetListFilter
            {
                UserId = userId,
                BondTicker = ticker,
                PageNumber = 0,
                PageSize = 0,
                SortBy = "Date",
                IsAscending = true,
            }, CancellationToken.None));
}
