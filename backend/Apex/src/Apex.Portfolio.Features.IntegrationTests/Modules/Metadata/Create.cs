using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.IntegrationTests.Modules.Metadata.Services;
using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Shared.Core.Exceptions;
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
        var seeded = await _dataService.SeedData(3, type);

        var created = await _dataService.Create(type);

        created.Priority.ShouldBe(seeded.Max(metadata => metadata.Priority) + 1);
    }

    [Fact]
    public async Task Should_Assign_Priority_Within_Type()
    {
        var sector = await _dataService.Create(MetadataType.Sector);
        await _dataService.SeedData(3, MetadataType.Currency);

        var created = await _dataService.Create(MetadataType.Sector);

        created.Priority.ShouldBe(sector.Priority + 1);
    }

    [Fact]
    public async Task Should_Ignore_Request_Priority()
    {
        var seeded = await _dataService.Create(MetadataType.Currency);

        var model = Faker.FakeModel<CreateRequest>(MetadataType.Currency);
        model.Priority = int.MaxValue;

        var created = await Fixture.UseServiceAsync<CreateHandler, MetadataModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        created.Priority.ShouldBe(seeded.Priority + 1);
    }
}
