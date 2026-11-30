using Apex.Portfolio.Domain.Enums;
using InstrumentMetadataFeatures = Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using Apex.Portfolio.Features.Modules.Issuers.Details;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Issuers.Details;

[Collection(nameof(SeedFixture))]
public class CreateTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    [Fact]
    public async Task Should_Create_Issuer()
    {
        var created = await Fixture.CreateIssuer();

        created.Id.ShouldBeGreaterThan(0);
        created.Sector.ShouldNotBeNull();
        created.Sector.Name.ShouldNotBeEmpty();
        created.Sector.Type.ShouldBe(MetadataType.Sector);
        created.Rating.ShouldBeNull();
    }

    [Fact]
    public async Task Should_Create_Issuer_With_Rating()
    {
        var ratingId = await Fixture.CreateAttribute(MetadataType.Rating);
        var sectorId = await Fixture.CreateAttribute(MetadataType.Sector);

        var model = Faker.FakeModel<CreateRequest>(
            new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = sectorId },
            new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = ratingId });

        var created = await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        created.Rating.ShouldNotBeNull();
        created.Rating.Id.ShouldBe(ratingId);
        created.Rating.Type.ShouldBe(MetadataType.Rating);
    }

    [Fact]
    public async Task Should_Create_Issuer_Without_Sector()
    {
        var model = Faker.FakeModel<CreateRequest>();
        model.UserId = SliceFixture.FakeUserId();

        var created = await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        created.Id.ShouldBeGreaterThan(0);
        created.Sector.ShouldBeNull();
        created.Rating.ShouldBeNull();
    }

    [Fact]
    public async Task Should_Throw_On_Duplicate_Name_For_Same_User()
    {
        var userId = SliceFixture.FakeUserId();
        var sectorId = await Fixture.CreateAttribute(MetadataType.Sector);

        var model = Faker.FakeModel<CreateRequest>(new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = sectorId });
        model.UserId = userId;
        await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        var duplicate = Faker.FakeModel<CreateRequest>(new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = sectorId });
        duplicate.UserId = userId;
        duplicate.Name = model.Name;

        await Should.ThrowAsync<ConflictException>(() =>
            Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
                svc.Handle(duplicate, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Allow_Same_Name_For_Different_Users()
    {
        var sectorId = await Fixture.CreateAttribute(MetadataType.Sector);
        var name = $"SHARED_{Guid.NewGuid():N}";

        var first = Faker.FakeModel<CreateRequest>(new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = sectorId });
        first.Name = name;
        var second = Faker.FakeModel<CreateRequest>(new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = sectorId });
        second.Name = name;

        var createdFirst = await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(first, CancellationToken.None));
        var createdSecond = await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(second, CancellationToken.None));

        createdFirst.Id.ShouldNotBe(createdSecond.Id);
    }
}
