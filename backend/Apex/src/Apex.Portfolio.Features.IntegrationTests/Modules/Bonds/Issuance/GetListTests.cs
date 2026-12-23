using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Bonds.Issuance;
using Apex.Shared.Models.Pagination;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Issuance;

[Collection(nameof(SeedFixture))]
public class GetListTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    private async Task<BondModel> CreateBond(string userId, int? currencyId = null, Features.Modules.Issuers.IssuerModel? issuer = null)
    {
        var model = Faker.FakeModel<CreateRequest>(
            currencyId ?? await Fixture.CreateAttribute(MetadataType.Currency),
            await Fixture.CreateAttribute(MetadataType.PaymentFrequency),
            issuer ?? await Fixture.CreateIssuer(userId));
        model.UserId = userId;

        return await Fixture.UseServiceAsync<CreateHandler, BondModel>(svc =>
            svc.Handle(model, CancellationToken.None));
    }

    [Fact]
    public async Task Should_Returns_Empty()
    {
        var result = await GetList(new GetListFilter { UserId = SeedFixture.FakeUserId() });

        result.ShouldNotBeNull();
        result.TotalCount.ShouldBe(0);
        result.Data.ShouldBeEmpty();
    }

    [Fact]
    public async Task Should_Return_Created_Bonds()
    {
        var created = await Fixture.SeedBonds(3);

        var result = await GetList(new GetListFilter { UserId = created[0].UserId, PageSize = 10 });

        result.ShouldNotBeNull();
        result.TotalCount.ShouldBe(3);
        result.Data.Count.ShouldBe(3);

        foreach (var expected in created)
        {
            var item = result.Data.Find(d => d.Ticker == expected.Ticker);
            item.ShouldNotBeNull();
            item.Issuer.Name.ShouldBe(expected.Issuer!.Name);
            item.Currency.Id.ShouldBe(expected.CurrencyId);
        }
    }

    [Fact]
    public async Task Should_List_Only_Own_Bonds()
    {
        var owner = SeedFixture.FakeUserId();
        var stranger = SeedFixture.FakeUserId();

        var own = await CreateBond(owner);
        await CreateBond(stranger);

        var result = await GetList(new GetListFilter { UserId = owner, PageSize = 10 });

        result.TotalCount.ShouldBe(1);
        result.Data.ShouldContain(d => d.Ticker == own.Ticker);
    }

    [Fact]
    public async Task Should_Return_Total_Count()
    {
        const int total = 5;
        var created = await Fixture.SeedBonds(total);

        var result = await GetList(new GetListFilter { UserId = created[0].UserId, PageSize = 2 });

        result.TotalCount.ShouldBe(total);
        result.Data.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Should_Pagination_First_Page()
    {
        var created = await Fixture.SeedBonds(5);

        var result = await GetList(new GetListFilter { UserId = created[0].UserId, PageNumber = 0, PageSize = 2 });

        result.TotalCount.ShouldBe(5);
        result.Data.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Should_Pagination_Second_Page()
    {
        var created = await Fixture.SeedBonds(5);

        var result = await GetList(new GetListFilter { UserId = created[0].UserId, PageNumber = 1, PageSize = 2 });

        result.TotalCount.ShouldBe(5);
        result.Data.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Get_List_Pagination_Last_Page_Partial()
    {
        var created = await Fixture.SeedBonds(5);

        var result = await GetList(new GetListFilter { UserId = created[0].UserId, PageNumber = 2, PageSize = 2 });

        result.TotalCount.ShouldBe(5);
        result.Data.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Should_Page_Out_Of_Range_Returns_Empty()
    {
        var created = await Fixture.SeedBonds(3);

        var result = await GetList(new GetListFilter { UserId = created[0].UserId, PageNumber = 10, PageSize = 2 });

        result.TotalCount.ShouldBe(3);
        result.Data.ShouldBeEmpty();
    }

    [Fact]
    public async Task Should_Filter_By_Currency_Returns_Only_Selected()
    {
        var currency = await Fixture.CreateAttribute(MetadataType.Currency);
        var userId = SeedFixture.FakeUserId();

        await CreateBond(userId, currency);
        await CreateBond(userId, currency);
        await CreateBond(userId);

        var result = await GetList(new GetListFilter { UserId = userId, CurrencyId = currency, PageSize = 10 });

        result.TotalCount.ShouldBe(2);
        result.Data.ShouldAllBe(d => d.Currency.Id == currency);
    }

    [Fact]
    public async Task Should_Filter_By_Sector()
    {
        var userId = SeedFixture.FakeUserId();
        var searched = await Fixture.CreateAttribute(MetadataType.Sector);

        await CreateBond(userId, issuer: await Fixture.CreateIssuer(userId, sectorId: searched));
        await CreateBond(userId, issuer: await Fixture.CreateIssuer(userId, sectorId: await Fixture.CreateAttribute(MetadataType.Sector)));

        var result = await GetList(new GetListFilter { UserId = userId, SectorId = searched, PageSize = 10 });

        result.TotalCount.ShouldBe(1);
        result.Data.ShouldAllBe(d => d.Sector!.Id == searched);
    }

    [Fact]
    public async Task Should_Filter_By_Rating()
    {
        var userId = SeedFixture.FakeUserId();
        var searched = await Fixture.CreateAttribute(MetadataType.CreditRating);

        await CreateBond(userId, issuer: await Fixture.CreateIssuer(userId, creditRatingId: searched));
        await CreateBond(userId, issuer: await Fixture.CreateIssuer(userId, creditRatingId: await Fixture.CreateAttribute(MetadataType.CreditRating)));

        var result = await GetList(new GetListFilter { UserId = userId, CreditRatingId = searched, PageSize = 10 });

        result.TotalCount.ShouldBe(1);
        result.Data.ShouldAllBe(d => d.CreditRating!.Id == searched);
    }

    [Fact]
    public async Task Should_Return_Metadata_Objects_In_List()
    {
        var userId = SeedFixture.FakeUserId();
        var sector = await Fixture.CreateAttribute(MetadataType.Sector);
        var rating = await Fixture.CreateAttribute(MetadataType.CreditRating);

        await CreateBond(userId, issuer: await Fixture.CreateIssuer(userId, sectorId: sector, creditRatingId: rating));

        var result = await GetList(new GetListFilter { UserId = userId, PageSize = 10 });

        var item = result.Data.Single();
        item.Sector.ShouldNotBeNull();
        item.Sector.Id.ShouldBe(sector);
        item.Sector.Type.ShouldBe(MetadataType.Sector);
        item.CreditRating.ShouldNotBeNull();
        item.CreditRating.Id.ShouldBe(rating);
        item.Currency.ShouldNotBeNull();
        item.PaymentFrequency.ShouldNotBeNull();
    }

    [Fact]
    public async Task Should_Filter_By_Issuer_Name()
    {
        var userId = SeedFixture.FakeUserId();
        var issuer = await Fixture.CreateIssuer(userId);
        var currency = await Fixture.CreateAttribute(MetadataType.Currency);
        var frequency = await Fixture.CreateAttribute(MetadataType.PaymentFrequency);

        var model = Faker.FakeModel<CreateRequest>(currency, frequency, issuer);
        model.UserId = userId;
        await Fixture.UseServiceAsync<CreateHandler, BondModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        await CreateBond(userId);

        var result = await GetList(new GetListFilter { UserId = userId, FreeText = issuer.Name, PageSize = 10 });

        result.TotalCount.ShouldBe(1);
        result.Data.ShouldAllBe(d => d.Issuer.Id == issuer.Id);
    }

    [Fact]
    public async Task Should_Sort_By_Ticker_Ascending()
    {
        var created = await Fixture.SeedBonds(3);

        var result = await GetList(new GetListFilter { UserId = created[0].UserId, SortBy = "Ticker", IsAscending = true, PageSize = 10 });

        result.Data.Select(d => d.Ticker).ShouldBeInOrder(SortDirection.Ascending);
    }

    private Task<PageDataResponse<BondListViewModel>> GetList(GetListFilter filter) =>
        Fixture.UseServiceAsync<GetListHandler, PageDataResponse<BondListViewModel>>(svc => svc.Handle(filter, CancellationToken.None));
}
