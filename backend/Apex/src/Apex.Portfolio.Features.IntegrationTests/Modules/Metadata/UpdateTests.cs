using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.IntegrationTests.Modules.Metadata.Services;
using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Metadata;

[Collection(nameof(SeedFixture))]
public class UpdateTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    private readonly DataService _dataService = new(fixture);

    [Fact]
    public async Task Should_Throw_Not_Found_When_Update_Missing_Id()
    {
        var model = Faker.FakeModel<UpdateRequest>(MetadataType.Currency);

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, MetadataModel>(svc =>
                svc.Handle(new MetadataQuery { Id = int.MaxValue }, model, CancellationToken.None)));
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
    public async Task Should_Rename_Metadata(MetadataType type)
    {
        var created = await _dataService.Create(type);

        var update = Faker.FakeModel<UpdateRequest>(created.Type, created.Id);
        update.Name = $"RENAMED_{Guid.NewGuid():N}";

        var updated = await Fixture.UseServiceAsync<UpdateHandler, MetadataModel>(svc =>
            svc.Handle(new MetadataQuery { Id = created.Id }, update, CancellationToken.None));

        updated.Id.ShouldBe(created.Id);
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
    public async Task Should_Throw_When_Type_Changed(MetadataType type)
    {
        var created = await _dataService.Create(type);

        var update = Faker.FakeModel<UpdateRequest>(created.Type, created.Id);
        update.Type = new Bogus.Faker().PickRandomWithout(type);

        await Should.ThrowAsync<BadRequestException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, MetadataModel>(svc =>
                svc.Handle(new MetadataQuery { Id = created.Id }, update, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Throw_When_Rename_Duplicates_Other()
    {
        var first = await _dataService.Create(MetadataType.Currency);
        var second = await _dataService.Create(MetadataType.Currency);

        var update = Faker.FakeModel<UpdateRequest>(second.Type, second.Id);
        update.Name = first.Name;

        await Should.ThrowAsync<BadRequestException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, MetadataModel>(svc =>
                svc.Handle(new MetadataQuery { Id = second.Id }, update, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Allow_Rename_To_Same_Name()
    {
        var created = await _dataService.Create(MetadataType.Currency);

        var update = Faker.FakeModel<UpdateRequest>(created.Type, created.Id);
        update.Name = created.Name;

        var updated = await Fixture.UseServiceAsync<UpdateHandler, MetadataModel>(svc =>
            svc.Handle(new MetadataQuery { Id = created.Id }, update, CancellationToken.None));

        updated.Id.ShouldBe(created.Id);
    }

    [Fact]
    public async Task Should_Allow_Rename_To_Name_Of_Different_Type()
    {
        var currency = await _dataService.Create(MetadataType.Currency);
        var sector = await _dataService.Create(MetadataType.Sector);

        var update = Faker.FakeModel<UpdateRequest>(sector.Type, sector.Id);
        update.Name = currency.Name;

        var updated = await Fixture.UseServiceAsync<UpdateHandler, MetadataModel>(svc =>
            svc.Handle(new MetadataQuery { Id = sector.Id }, update, CancellationToken.None));

        updated.Id.ShouldBe(sector.Id);
    }
}
