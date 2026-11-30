using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.IntegrationTests.Modules.InstrumentMetadata.Details.Services;
using Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.InstrumentMetadata.Details;

[Collection(nameof(SeedFixture))]
public class GetTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    private readonly DataService _dataService = new(fixture);

    [Theory]
    [InlineData(MetadataType.Currency)]
    [InlineData(MetadataType.PaymentFrequency)]
    [InlineData(MetadataType.Sector)]
    [InlineData(MetadataType.Rating)]
    public async Task Should_Return_Metadata_By_Id(MetadataType type)
    {
        var created = await _dataService.Create(type);

        var result = await Fixture.UseServiceAsync<GetHandler, InstrumentMetadataModel>(svc =>
            svc.Handle(created.Id, CancellationToken.None));

        result.ShouldNotBeNull();
        result.Name.ShouldBe(created.Name);
        result.Type.ShouldBe(type);
    }

    [Fact]
    public async Task Should_Throw_Not_Found_For_Missing_Id()
    {
        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, InstrumentMetadataModel>(svc =>
                svc.Handle(int.MaxValue, CancellationToken.None)));
    }
}
