using Apex.Portfolio.Features.Modules.Bonds.Coupons;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Models.Pagination;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Coupons;

[Collection(nameof(SeedFixture))]
public class ImportTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    [Fact]
    public async Task Should_Delete_All_Old_Rows_And_Load_New_From_Csv()
    {
        var bond = await Fixture.CreateBond();
        await Fixture.ImportCoupons(
            bond.Ticker,
            bond.UserId,
            (new DateOnly(2026, 1, 1), 10m),
            (new DateOnly(2026, 2, 1), 10m));

        var result = await Import(bond.Ticker, bond.UserId, "Date;Coupon\r\n01.03.2027;38.12\r\n01.09.2027;38.12\r\n01.03.2034;25.50");

        var list = await GetList(bond.Ticker, bond.UserId);

        list.TotalCount.ShouldBe(3);
        list.Data.ShouldBe(result.Data, ignoreOrder: false);
        list.Data[2].Date.ShouldBe(new DateOnly(2034, 3, 1));
        list.Data[2].Amount.ShouldBe(25.50m);
    }

    [Theory]
    [InlineData("01.03.2027")]
    [InlineData("bad;row")]
    [InlineData("Date;Coupon\r\n01.03.2027;-38.12")]
    [InlineData("Date;Coupon\r\n01.03.2027;38,12")]
    [InlineData("Date;Coupon\r\n01.03.2027;38.12\r\n01.03.2027;39")]
    [InlineData("")]
    public async Task Should_Reject_Broken_Csv_And_Keep_Old_Rows(string csv)
    {
        var bond = await Fixture.CreateBond();
        await Fixture.ImportCoupons(bond.Ticker, bond.UserId, (new DateOnly(2026, 1, 1), 10m));

        await Should.ThrowAsync<ValidationException>(() => Import(bond.Ticker, bond.UserId, csv));

        var list = await GetList(bond.Ticker, bond.UserId);

        list.TotalCount.ShouldBe(1);
        list.Data.ShouldHaveSingleItem().Amount.ShouldBe(10m);
    }

    private Task<PageDataResponse<BondCouponListModel>> Import(string ticker, string userId, string csv) =>
        Fixture.ExecuteScopeAsync(async sp => await sp.GetRequiredService<ImportHandler>()
            .Handle(ticker, new ImportRequest { UserId = userId, Csv = csv }, CancellationToken.None));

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
