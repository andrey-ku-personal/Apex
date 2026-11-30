using InstrumentMetadataFeatures = Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using Apex.Portfolio.Features.Modules.Issuers.Details;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Issuers.Details;

[Collection(nameof(SeedFixture))]
public class UpdateTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    [Fact]
    public async Task Should_Throw_Not_Found_When_Update_Missing_Id()
    {
        var sectorId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);

        var model = Faker.FakeModel<UpdateRequest>(new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = sectorId });
        model.UserId = SliceFixture.FakeUserId();

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, IssuerModel>(svc =>
                svc.Handle(new IssuerQuery { Id = int.MaxValue, UserId = SliceFixture.FakeUserId() }, model, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Rename_Issuer()
    {
        var created = await Fixture.CreateIssuer();

        var update = Faker.FakeModel<UpdateRequest>(created.Sector!);
        update.UserId = created.UserId;
        update.Name = $"RENAMED_{Guid.NewGuid():N}";

        var updated = await Fixture.UseServiceAsync<UpdateHandler, IssuerModel>(svc =>
            svc.Handle(new IssuerQuery { Id = created.Id, UserId = created.UserId }, update, CancellationToken.None));

        updated.Name.ShouldBe(update.Name);
    }

    [Fact]
    public async Task Should_Set_Rating_On_Update()
    {
        var created = await Fixture.CreateIssuer();
        var ratingId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Rating);

        var update = Faker.FakeModel<UpdateRequest>(created.Sector!, new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = ratingId });
        update.UserId = created.UserId;
        update.Name = created.Name;

        var updated = await Fixture.UseServiceAsync<UpdateHandler, IssuerModel>(svc =>
            svc.Handle(new IssuerQuery { Id = created.Id, UserId = created.UserId }, update, CancellationToken.None));

        updated.Rating.ShouldNotBeNull();
        updated.Rating.Id.ShouldBe(ratingId);
    }

    [Fact]
    public async Task Should_Throw_Not_Found_For_Foreign_User()
    {
        var created = await Fixture.CreateIssuer();

        var update = Faker.FakeModel<UpdateRequest>(created.Sector!);
        update.UserId = SliceFixture.FakeUserId();

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, IssuerModel>(svc =>
                svc.Handle(new IssuerQuery { Id = created.Id, UserId = SliceFixture.FakeUserId() }, update, CancellationToken.None)));
    }
}
