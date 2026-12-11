using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.IntegrationTests.Modules.Metadata.Services;
using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Models.Pagination;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Metadata;

[Collection(nameof(SeedFixture))]
public class CreateTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    private readonly DataService _dataService = new(fixture);

    [Theory]
    [InlineData(MetadataType.Currency)]
    [InlineData(MetadataType.PaymentFrequency)]
    [InlineData(MetadataType.Sector)]
    [InlineData(MetadataType.Rating)]
    [InlineData(MetadataType.Market)]
    public async Task Should_Create_Metadata(MetadataType type)
    {
        var created = await _dataService.Create(type);

        created.Id.ShouldBeGreaterThan(0);

        var result = await Fixture.UseServiceAsync<GetHandler, MetadataModel>(svc =>
            svc.Handle(created.Id, CancellationToken.None));

        result.Type.ShouldBe(type);
    }

    [Theory]
    [InlineData(MetadataType.Currency)]
    [InlineData(MetadataType.PaymentFrequency)]
    [InlineData(MetadataType.Sector)]
    [InlineData(MetadataType.Rating)]
    [InlineData(MetadataType.Market)]
    public async Task Should_Throw_On_Duplicate_Name(MetadataType type)
    {
        await _dataService.Create(type, "DUPLICATE");

        var model = Faker.FakeModel<CreateRequest>(type);
        model.Name = "DUPLICATE";

        await Should.ThrowAsync<BadRequestException>(() =>
            Fixture.UseServiceAsync<CreateHandler, MetadataModel>(svc =>
                svc.Handle(model, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Create_Same_Name_In_Different_Type()
    {
        await _dataService.Create(MetadataType.Currency, "SHARED_NAME");

        var created = await _dataService.Create(MetadataType.Sector, "SHARED_NAME");

        created.Id.ShouldBeGreaterThan(0);
    }

    [Theory]
    [InlineData(MetadataType.Currency)]
    [InlineData(MetadataType.PaymentFrequency)]
    [InlineData(MetadataType.Sector)]
    [InlineData(MetadataType.Rating)]
    [InlineData(MetadataType.Market)]
    public async Task Should_Assign_Last_Priority(MetadataType type)
    {
        await _dataService.SeedData(3, type);

        var created = await _dataService.Create(type);

        var page = await Fixture.UseServiceAsync<GetListHandler, PageDataResponse<MetadataListModel>>(svc =>
            svc.Handle(new GetListFilter { Type = type, PageSize = 0 }, CancellationToken.None));

        var row = page.Data.Single(metadata => metadata.Id == created.Id);

        row.Priority.ShouldBe(page.Data.Where(metadata => metadata.Id != created.Id).Max(metadata => metadata.Priority) + 1);
    }

    [Fact]
    public async Task Should_Assign_Priority_Within_Type()
    {
        var sector = await _dataService.Create(MetadataType.Sector);
        await _dataService.SeedData(3, MetadataType.Currency);

        var created = await _dataService.Create(MetadataType.Sector);

        var page = await Fixture.UseServiceAsync<GetListHandler, PageDataResponse<MetadataListModel>>(svc =>
            svc.Handle(new GetListFilter { Type = MetadataType.Sector, PageSize = 0 }, CancellationToken.None));

        page.Data.Single(metadata => metadata.Id == created.Id).Priority
            .ShouldBe(page.Data.Single(metadata => metadata.Id == sector.Id).Priority + 1);
    }

    [Fact]
    public async Task Should_Ignore_Request_Priority()
    {
        await _dataService.Create(MetadataType.Currency);

        var model = Faker.FakeModel<CreateRequest>(MetadataType.Currency);
        model.Priority = int.MaxValue;

        var created = await Fixture.UseServiceAsync<CreateHandler, MetadataModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        var page = await Fixture.UseServiceAsync<GetListHandler, PageDataResponse<MetadataListModel>>(svc =>
            svc.Handle(new GetListFilter { Type = MetadataType.Currency, PageSize = 0 }, CancellationToken.None));

        var row = page.Data.Single(metadata => metadata.Id == created.Id);

        row.Priority.ShouldBe(page.Data.Where(metadata => metadata.Id != created.Id).Max(metadata => metadata.Priority) + 1);
    }
}