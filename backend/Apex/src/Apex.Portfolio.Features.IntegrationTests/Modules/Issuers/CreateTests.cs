using Apex.Portfolio.Domain.Enums;
using MetadataFeatures = Apex.Portfolio.Features.Modules.Metadata;
using Apex.Portfolio.Features.Modules.Issuers;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Issuers;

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
        created.SubSector.ShouldBeNull();
        created.RiskRating.ShouldBeNull();
        created.TrustLevel.ShouldBeNull();
        created.LegalForm.ShouldBeNull();
    }

    [Fact]
    public async Task Should_Create_Issuer_With_Metadata()
    {
        var sectorId = await Fixture.CreateAttribute(MetadataType.Sector);
        var subSectorId = await Fixture.CreateAttribute(MetadataType.SubSector);
        var riskRatingId = await Fixture.CreateAttribute(MetadataType.RiskRating);
        var trustLevelId = await Fixture.CreateAttribute(MetadataType.TrustLevel);
        var legalFormId = await Fixture.CreateAttribute(MetadataType.LegalForm);

        var model = Faker.FakeModel<CreateRequest>(
            new MetadataFeatures.MetadataModel { Id = sectorId },
            new MetadataFeatures.MetadataModel { Id = riskRatingId });
        model.SubSector = new MetadataFeatures.MetadataModel { Id = subSectorId };
        model.TrustLevel = new MetadataFeatures.MetadataModel { Id = trustLevelId };
        model.LegalForm = new MetadataFeatures.MetadataModel { Id = legalFormId };

        var created = await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        created.Sector.ShouldNotBeNull();
        created.Sector.Id.ShouldBe(sectorId);
        created.SubSector.ShouldNotBeNull();
        created.SubSector.Id.ShouldBe(subSectorId);
        created.SubSector.Type.ShouldBe(MetadataType.SubSector);
        created.RiskRating.ShouldNotBeNull();
        created.RiskRating.Id.ShouldBe(riskRatingId);
        created.RiskRating.Type.ShouldBe(MetadataType.RiskRating);
        created.TrustLevel.ShouldNotBeNull();
        created.TrustLevel.Id.ShouldBe(trustLevelId);
        created.TrustLevel.Type.ShouldBe(MetadataType.TrustLevel);
        created.LegalForm.ShouldNotBeNull();
        created.LegalForm.Id.ShouldBe(legalFormId);
        created.LegalForm.Type.ShouldBe(MetadataType.LegalForm);
    }

    [Fact]
    public async Task Should_Create_Issuer_Without_Sector()
    {
        var model = Faker.FakeModel<CreateRequest>();
        model.UserId = SeedFixture.FakeUserId();

        var created = await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        created.Id.ShouldBeGreaterThan(0);
        created.Sector.ShouldBeNull();
        created.SubSector.ShouldBeNull();
        created.RiskRating.ShouldBeNull();
        created.TrustLevel.ShouldBeNull();
        created.LegalForm.ShouldBeNull();
    }

    [Fact]
    public async Task Should_Throw_On_Duplicate_Name_For_Same_User()
    {
        var userId = SeedFixture.FakeUserId();
        var sectorId = await Fixture.CreateAttribute(MetadataType.Sector);

        var model = Faker.FakeModel<CreateRequest>(new MetadataFeatures.MetadataModel { Id = sectorId });
        model.UserId = userId;
        await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        var duplicate = Faker.FakeModel<CreateRequest>(new MetadataFeatures.MetadataModel { Id = sectorId });
        duplicate.UserId = userId;
        duplicate.Name = model.Name;

        await Should.ThrowAsync<BadRequestException>(() =>
            Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
                svc.Handle(duplicate, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Throw_When_Sector_Missing()
    {
        var model = Faker.FakeModel<CreateRequest>(new MetadataFeatures.MetadataModel { Id = int.MaxValue });
        model.UserId = SeedFixture.FakeUserId();

        await Should.ThrowAsync<BadRequestException>(() =>
            Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
                svc.Handle(model, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Allow_Same_Name_For_Different_Users()
    {
        var sectorId = await Fixture.CreateAttribute(MetadataType.Sector);
        var name = $"SHARED_{Guid.NewGuid():N}";

        var first = Faker.FakeModel<CreateRequest>(new MetadataFeatures.MetadataModel { Id = sectorId });
        first.Name = name;
        var second = Faker.FakeModel<CreateRequest>(new MetadataFeatures.MetadataModel { Id = sectorId });
        second.Name = name;

        var createdFirst = await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(first, CancellationToken.None));
        var createdSecond = await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(second, CancellationToken.None));

        createdFirst.Id.ShouldNotBe(createdSecond.Id);
    }
}
