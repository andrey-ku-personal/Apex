using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.IntegrationTests.Modules.InstrumentMetadata.Details.Services;
using Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.InstrumentMetadata.Details;

[Collection(nameof(SeedFixture))]
public class CreateTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    private readonly DataService _dataService = new(fixture);

    [Theory]
    [InlineData(MetadataType.Currency)]
    [InlineData(MetadataType.PaymentFrequency)]
    [InlineData(MetadataType.Sector)]
    [InlineData(MetadataType.Rating)]
    public async Task Should_Create_Metadata(MetadataType type)
    {
        var created = await _dataService.Create(type);

        created.Id.ShouldBeGreaterThan(0);

        var result = await Fixture.UseServiceAsync<GetHandler, InstrumentMetadataModel>(svc =>
            svc.Handle(created.Id, CancellationToken.None));

        result.Type.ShouldBe(type);
    }

    [Theory]
    [InlineData(MetadataType.Currency)]
    [InlineData(MetadataType.PaymentFrequency)]
    [InlineData(MetadataType.Sector)]
    [InlineData(MetadataType.Rating)]
    public async Task Should_Throw_On_Duplicate_Name(MetadataType type)
    {
        await _dataService.Create(type, "DUPLICATE");

        var model = Faker.FakeModel<CreateRequest>(type);
        model.Name = "DUPLICATE";

        await Should.ThrowAsync<ConflictException>(() =>
            Fixture.UseServiceAsync<CreateHandler, InstrumentMetadataModel>(svc =>
                svc.Handle(model, CancellationToken.None)));
    }
}
