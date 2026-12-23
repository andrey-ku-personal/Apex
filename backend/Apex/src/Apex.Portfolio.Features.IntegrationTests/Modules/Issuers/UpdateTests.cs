using MetadataFeatures = Apex.Portfolio.Features.Modules.Metadata;
using Apex.Portfolio.Features.Modules.Issuers;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Issuers;

[Collection(nameof(SeedFixture))]
public class UpdateTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    [Fact]
    public async Task Should_Throw_Not_Found_When_Update_Missing_Id()
    {
        var sectorId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);

        var model = Faker.FakeModel<UpdateRequest>(new MetadataFeatures.MetadataModel { Id = sectorId });
        model.UserId = SeedFixture.FakeUserId();

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, IssuerModel>(svc =>
                svc.Handle(new IssuerQuery { Id = int.MaxValue, UserId = SeedFixture.FakeUserId() }, model, CancellationToken.None)));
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
    public async Task Should_Set_Metadata_On_Update()
    {
        var created = await Fixture.CreateIssuer();
        var subSectorId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.SubSector);
        var creditRatingId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.CreditRating);
        var trustRatingId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.TrustRating);
        var legalFormId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.LegalForm);

        var update = Faker.FakeModel<UpdateRequest>(
            created.Sector!,
            new MetadataFeatures.MetadataModel { Id = creditRatingId });
        update.UserId = created.UserId;
        update.Name = created.Name;
        update.SubSector = new MetadataFeatures.MetadataModel { Id = subSectorId };
        update.TrustRating = new MetadataFeatures.MetadataModel { Id = trustRatingId };
        update.LegalForm = new MetadataFeatures.MetadataModel { Id = legalFormId };

        var updated = await Fixture.UseServiceAsync<UpdateHandler, IssuerModel>(svc =>
            svc.Handle(new IssuerQuery { Id = created.Id, UserId = created.UserId }, update, CancellationToken.None));

        updated.SubSector.ShouldNotBeNull();
        updated.SubSector.Id.ShouldBe(subSectorId);
        updated.CreditRating.ShouldNotBeNull();
        updated.CreditRating.Id.ShouldBe(creditRatingId);
        updated.TrustRating.ShouldNotBeNull();
        updated.TrustRating.Id.ShouldBe(trustRatingId);
        updated.LegalForm.ShouldNotBeNull();
        updated.LegalForm.Id.ShouldBe(legalFormId);
    }

    [Fact]
    public async Task Should_Throw_Not_Found_For_Foreign_User()
    {
        var created = await Fixture.CreateIssuer();

        var update = Faker.FakeModel<UpdateRequest>(created.Sector!);
        update.UserId = SeedFixture.FakeUserId();

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, IssuerModel>(svc =>
                svc.Handle(new IssuerQuery { Id = created.Id, UserId = SeedFixture.FakeUserId() }, update, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Throw_When_Rename_Duplicates_Other()
    {
        var first = await Fixture.CreateIssuer();
        var second = await Fixture.CreateIssuer(first.UserId);

        var update = Faker.FakeModel<UpdateRequest>(second.Sector!);
        update.UserId = second.UserId;
        update.Name = first.Name;

        await Should.ThrowAsync<BadRequestException>(() =>
            Fixture.UseServiceAsync<UpdateHandler, IssuerModel>(svc =>
                svc.Handle(new IssuerQuery { Id = second.Id, UserId = second.UserId }, update, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Allow_Rename_To_Same_Name()
    {
        var created = await Fixture.CreateIssuer();

        var update = Faker.FakeModel<UpdateRequest>(created.Sector!);
        update.UserId = created.UserId;
        update.Name = created.Name;

        var updated = await Fixture.UseServiceAsync<UpdateHandler, IssuerModel>(svc =>
            svc.Handle(new IssuerQuery { Id = created.Id, UserId = created.UserId }, update, CancellationToken.None));

        updated.Id.ShouldBe(created.Id);
    }

    [Fact]
    public async Task Should_Allow_Rename_To_Foreign_User_Name()
    {
        var first = await Fixture.CreateIssuer();
        var second = await Fixture.CreateIssuer();

        var update = Faker.FakeModel<UpdateRequest>(second.Sector!);
        update.UserId = second.UserId;
        update.Name = first.Name;

        var updated = await Fixture.UseServiceAsync<UpdateHandler, IssuerModel>(svc =>
            svc.Handle(new IssuerQuery { Id = second.Id, UserId = second.UserId }, update, CancellationToken.None));

        updated.Id.ShouldBe(second.Id);
    }
}
