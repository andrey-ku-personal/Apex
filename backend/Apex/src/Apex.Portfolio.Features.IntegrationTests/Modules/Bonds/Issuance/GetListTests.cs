using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Bonds.Issuance;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Models.Pagination;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Issuance;

[Collection(nameof(SeedFixture))]
public class GetListTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    private async Task<BondModel> CreateBond(string userId, Action<CreateRequest>? configure = null)
    {
        var model = Faker.FakeModel<CreateRequest>(
            await Fixture.CreateAttribute(MetadataType.Currency),
            await Fixture.CreateAttribute(MetadataType.PaymentFrequency),
            await Fixture.CreateIssuer(userId));
        model.UserId = userId;
        configure?.Invoke(model);
        model.IndexCurrencyRate ??= model.IndexCurrencyId is null ? null : 2.8508m;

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
            item.ParPrice.ShouldBe(expected.ParPrice);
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
    public async Task Should_Filter_By_Issuer_Returns_Only_Selected()
    {
        var userId = SeedFixture.FakeUserId();
        var issuer = await Fixture.CreateIssuer(userId);

        await CreateBond(userId, m => m.Issuer = issuer);
        await CreateBond(userId, m => m.Issuer = issuer);
        await CreateBond(userId);

        var result = await GetList(new GetListFilter { UserId = userId, IssuerId = issuer.Id, PageSize = 10 });

        result.TotalCount.ShouldBe(2);
        result.Data.ShouldAllBe(d => d.Issuer.Id == issuer.Id);
    }

    [Fact]
    public async Task Should_Filter_By_Index_Currency()
    {
        var userId = SeedFixture.FakeUserId();
        var indexCurrency = await Fixture.CreateAttribute(MetadataType.Currency);

        await CreateBond(userId, m => m.IndexCurrencyId = indexCurrency);
        await CreateBond(userId, m => m.IndexCurrencyId = indexCurrency);
        await CreateBond(userId);

        var result = await GetList(new GetListFilter { UserId = userId, IndexCurrencyId = indexCurrency, PageSize = 10 });

        result.TotalCount.ShouldBe(2);
        result.Data.ShouldAllBe(d => d.IndexCurrency!.Id == indexCurrency);
    }

    [Fact]
    public async Task Should_Filter_By_RefinancingLinked()
    {
        var userId = SeedFixture.FakeUserId();

        var linked1 = await CreateBond(userId, m => m.IsRefinancingLinked = true);
        var linked2 = await CreateBond(userId, m => m.IsRefinancingLinked = true);
        await CreateBond(userId, m => m.IsRefinancingLinked = false);

        var result = await GetList(new GetListFilter { UserId = userId, IsRefinancingLinked = true, PageSize = 10 });

        result.TotalCount.ShouldBe(2);
        result.Data.ShouldContain(d => d.Ticker == linked1.Ticker);
        result.Data.ShouldContain(d => d.Ticker == linked2.Ticker);
    }

    [Fact]
    public async Task Should_Return_Metadata_Objects_In_List()
    {
        var userId = SeedFixture.FakeUserId();
        var indexCurrency = await Fixture.CreateAttribute(MetadataType.Currency);
        var issuer = await Fixture.CreateIssuer(userId);

        var created = await CreateBond(userId, m =>
        {
            m.Issuer = issuer;
            m.IndexCurrencyId = indexCurrency;
        });

        var result = await GetList(new GetListFilter { UserId = userId, PageSize = 10 });

        var item = result.Data.Single();
        item.Issuer.ShouldNotBeNull();
        item.Issuer.Id.ShouldBe(issuer.Id);
        item.IndexCurrency.ShouldNotBeNull();
        item.IndexCurrency.Id.ShouldBe(indexCurrency);
        item.IndexCurrency.Type.ShouldBe(MetadataType.Currency);
        item.ParPrice.ShouldBe(created.ParPrice);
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

    [Fact]
    public async Task Should_Treat_FreeText_Wildcards_As_Literal_Characters()
    {
        var userId = SeedFixture.FakeUserId();
        await CreateBond(userId, m => m.Ticker = "AAA_BBB");
        await CreateBond(userId, m => m.Ticker = "AAAXBBB");
        await CreateBond(userId, m => m.Ticker = "AAA%CCC");
        await CreateBond(userId, m => m.Ticker = "AAAQCCC");

        var underscore = await GetList(new GetListFilter { UserId = userId, FreeText = "AAA_BBB", PageSize = 10 });
        underscore.TotalCount.ShouldBe(1);
        underscore.Data.ShouldAllBe(d => d.Ticker == "AAA_BBB");

        var percent = await GetList(new GetListFilter { UserId = userId, FreeText = "AAA%CCC", PageSize = 10 });
        percent.TotalCount.ShouldBe(1);
        percent.Data.ShouldAllBe(d => d.Ticker == "AAA%CCC");
    }

    [Fact]
    public async Task Should_Throw_When_SortBy_Not_Sortable_Property()
    {
        var userId = SeedFixture.FakeUserId();

        await Should.ThrowAsync<ValidationException>(() =>
            GetList(new GetListFilter { UserId = userId, SortBy = "Issuer", PageSize = 10 }));
    }

    private Task<PageDataResponse<BondListViewModel>> GetList(GetListFilter filter) =>
        Fixture.UseServiceAsync<GetListHandler, PageDataResponse<BondListViewModel>>(svc => svc.Handle(filter, CancellationToken.None));
}
