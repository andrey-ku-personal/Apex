using System.Text.Json.Nodes;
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
    [InlineData(MetadataType.CreditRating)]
    [InlineData(MetadataType.SubSector)]
    [InlineData(MetadataType.TrustRating)]
    [InlineData(MetadataType.LegalForm)]
    [InlineData(MetadataType.Broker)]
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
    [InlineData(MetadataType.CreditRating)]
    [InlineData(MetadataType.SubSector)]
    [InlineData(MetadataType.TrustRating)]
    [InlineData(MetadataType.LegalForm)]
    [InlineData(MetadataType.Broker)]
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
    [InlineData(MetadataType.CreditRating)]
    [InlineData(MetadataType.SubSector)]
    [InlineData(MetadataType.TrustRating)]
    [InlineData(MetadataType.LegalForm)]
    [InlineData(MetadataType.Broker)]
    public async Task Should_Append_Created_Last(MetadataType type)
    {
        await _dataService.SeedData(3, type);

        var created = await _dataService.Create(type);

        var page = await Fixture.UseServiceAsync<GetListHandler, PageDataResponse<MetadataListModel>>(svc =>
            svc.Handle(new GetListFilter { Type = type, PageSize = 0 }, CancellationToken.None));

        page.Data[^1].Id.ShouldBe(created.Id);
    }

    [Fact]
    public async Task Should_Append_Within_Type()
    {
        var sector = await _dataService.Create(MetadataType.Sector);
        await _dataService.SeedData(3, MetadataType.Currency);

        var created = await _dataService.Create(MetadataType.Sector);

        var page = await Fixture.UseServiceAsync<GetListHandler, PageDataResponse<MetadataListModel>>(svc =>
            svc.Handle(new GetListFilter { Type = MetadataType.Sector, PageSize = 0 }, CancellationToken.None));

        page.Data.Select(metadata => metadata.Id).ShouldBe([sector.Id, created.Id]);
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

        page.Data[^1].Id.ShouldBe(created.Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("""{"days":[1,2,3,4,5],"slots":[{"from":"09:00","to":"18:00"}]}""")]
    [InlineData("""{"anything":"goes"}""")]
    public async Task Can_Save_Data(string? data)
    {
        var model = Faker.FakeModel<CreateRequest>(MetadataType.Broker);
        model.Data = data;

        var created = await Fixture.UseServiceAsync<CreateHandler, MetadataModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        var result = await Fixture.UseServiceAsync<GetHandler, MetadataModel>(svc =>
            svc.Handle(created.Id, CancellationToken.None));

        if (data is null)
        {
            result.Data.ShouldBeNull();
        }
        else
        {
            JsonNode.DeepEquals(JsonNode.Parse(data), JsonNode.Parse(result.Data!)).ShouldBeTrue();
        }
    }
}