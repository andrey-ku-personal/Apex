using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.IntegrationTests.Modules.InstrumentMetadata.Details.Services;
using Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.InstrumentMetadata.Details;

[Collection(nameof(SeedFixture))]
public class UpdateTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    private readonly DataService _dataService = new(fixture);

    [Fact]
    public async Task Should_Throw_Not_Found_When_Update_Missing_Id()
    {
        var model = Faker.FakeModel<UpdateRequest>(MetadataType.Currency);

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, InstrumentMetadataModel>(svc =>
                svc.Handle(int.MaxValue, model, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Rename_Metadata()
    {
        var created = await _dataService.Create(MetadataType.Currency);

        var update = Faker.FakeModel<UpdateRequest>(created.Type, created.Id);
        update.Name = $"RENAMED_{Guid.NewGuid():N}";

        var updated = await Fixture.UseServiceAsync<UpdateHandler, InstrumentMetadataModel>(svc =>
            svc.Handle(created.Id, update, CancellationToken.None));

        updated.Id.ShouldBe(created.Id);
    }

    [Fact]
    public async Task Should_Throw_When_Type_Changed()
    {
        var created = await _dataService.Create(MetadataType.Currency);

        var update = Faker.FakeModel<UpdateRequest>(created.Type, created.Id);
        update.Type = MetadataType.PaymentFrequency;

        await Should.ThrowAsync<BadRequestException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, InstrumentMetadataModel>(svc =>
                svc.Handle(created.Id, update, CancellationToken.None)));
    }
}
