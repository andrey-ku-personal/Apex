using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.IntegrationTests.Modules.Metadata.Services;
using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Shared.Models.Pagination;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Metadata;

[Collection(nameof(SeedFixture))]
public class GetListTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    private readonly DataService _dataService = new(fixture);

    [Fact]
    public async Task Should_Returns_Empty()
    {
        var result = await GetList(new GetListFilter());

        result.ShouldNotBeNull();
        result.TotalCount.ShouldBe(0);
        result.Data.ShouldBeEmpty();
    }

    [Fact]
    public async Task Should_Return_Created_Metadata()
    {
        var created = await _dataService.SeedData(3);

        var result = await GetList(new GetListFilter { PageSize = 10 });

        result.ShouldNotBeNull();
        result.TotalCount.ShouldBe(3);
        result.Data.Count.ShouldBe(3);

        foreach (var expected in created)
        {
            var item = result.Data.Find(d => d.Id == expected.Id);
            item.ShouldNotBeNull();
            item.Name.ShouldBe(expected.Name);
            item.Type.ShouldBe(expected.Type);
        }
    }

    [Fact]
    public async Task Should_Return_Total_Count()
    {
        const int total = 5;
        await _dataService.SeedData(total);

        var result = await GetList(new GetListFilter { PageSize = 2 });

        result.TotalCount.ShouldBe(total);
        result.Data.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Should_Pagination_First_Page()
    {
        await _dataService.SeedData(5);

        var result = await GetList(new GetListFilter { PageNumber = 0, PageSize = 2 });

        result.TotalCount.ShouldBe(5);
        result.Data.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Should_Pagination_Second_Page()
    {
        await _dataService.SeedData(5);

        var result = await GetList(new GetListFilter { PageNumber = 1, PageSize = 2 });

        result.TotalCount.ShouldBe(5);
        result.Data.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Get_List_Pagination_Last_Page_Partial()
    {
        await _dataService.SeedData(5);

        var result = await GetList(new GetListFilter { PageNumber = 2, PageSize = 2 });

        result.TotalCount.ShouldBe(5);
        result.Data.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Should_Page_Out_Of_Range_Returns_Empty()
    {
        await _dataService.SeedData(3);

        var result = await GetList(new GetListFilter { PageNumber = 10, PageSize = 2 });

        result.TotalCount.ShouldBe(3);
        result.Data.ShouldBeEmpty();
    }

    [Fact]
    public async Task Should_Filter_By_Type_Returns_Only_Selected_Type()
    {
        await _dataService.Create(MetadataType.Currency);
        await _dataService.Create(MetadataType.Currency);
        await _dataService.Create(MetadataType.PaymentFrequency);

        var result = await GetList(new GetListFilter { Type = MetadataType.Currency, PageSize = 10 });

        result.TotalCount.ShouldBe(2);
        result.Data.ShouldAllBe(d => d.Type == MetadataType.Currency);
    }

    [Theory]
    [InlineData(MetadataType.Currency)]
    [InlineData(MetadataType.PaymentFrequency)]
    [InlineData(MetadataType.Sector)]
    [InlineData(MetadataType.CreditRating)]
    [InlineData(MetadataType.SubSector)]
    [InlineData(MetadataType.TrustRating)]
    [InlineData(MetadataType.LegalForm)]
    [InlineData(MetadataType.Broker)]
    public async Task Should_Filter_By_Name(MetadataType type)
    {
        var created = await _dataService.Create(type);
        await _dataService.Create(type);

        var result = await GetList(new GetListFilter { FreeText = created.Name, PageSize = 10 });

        result.TotalCount.ShouldBe(1);
        result.Data.Single().Name.ShouldBe(created.Name);
    }

    [Fact]
    public async Task Should_Sort_By_Ascending()
    {
        await _dataService.SeedData(3);

        var result = await GetList(new GetListFilter { SortBy = "Id", IsAscending = true, PageSize = 10 });
        result.Data.Select(d => d.Id).ShouldBeInOrder(SortDirection.Ascending);

        var result2 = await GetList(new GetListFilter { SortBy = "Name", IsAscending = true, PageSize = 10 });
        result2.Data.Select(d => d.Name).ShouldBeInOrder(SortDirection.Ascending);
    }

    [Fact]
    public async Task Should_Sort_By_Descending()
    {
        await _dataService.SeedData(3);

        var result = await GetList(new GetListFilter { SortBy = "Id", IsAscending = false, PageSize = 10 });
        result.Data.Select(d => d.Id).ShouldBeInOrder(SortDirection.Descending);

        var result2 = await GetList(new GetListFilter { SortBy = "Name", IsAscending = false, PageSize = 10 });
        result2.Data.Select(d => d.Name).ShouldBeInOrder(SortDirection.Descending);
    }

    private Task<PageDataResponse<MetadataListModel>> GetList(GetListFilter filter) =>
        Fixture.UseServiceAsync<GetListHandler, PageDataResponse<MetadataListModel>>(svc =>
            svc.Handle(filter, CancellationToken.None));
}
