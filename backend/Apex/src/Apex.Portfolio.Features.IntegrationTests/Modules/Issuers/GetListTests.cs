using MetadataFeatures = Apex.Portfolio.Features.Modules.Metadata;
using Apex.Portfolio.Features.Modules.Issuers;
using Apex.Shared.Models.Pagination;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Issuers;

[Collection(nameof(SeedFixture))]
public class GetListTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    private async Task<IssuerModel> CreateIssuer(string userId)
    {
        var sectorId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);

        var model = Faker.FakeModel<CreateRequest>(new MetadataFeatures.MetadataModel { Id = sectorId });
        model.UserId = userId;

        return await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));
    }

    private Task<PageDataResponse<IssuerListModel>> GetList(GetListFilter filter) =>
        Fixture.UseServiceAsync<GetListHandler, PageDataResponse<IssuerListModel>>(svc =>
            svc.Handle(filter, CancellationToken.None));

    [Fact]
    public async Task Should_Returns_Empty()
    {
        var result = await GetList(new GetListFilter { UserId = SeedFixture.FakeUserId() });

        result.ShouldNotBeNull();
        result.TotalCount.ShouldBe(0);
        result.Data.ShouldBeEmpty();
    }

    [Fact]
    public async Task Should_List_Only_Own_Issuers()
    {
        var owner = SeedFixture.FakeUserId();
        var stranger = SeedFixture.FakeUserId();

        var own = await CreateIssuer(owner);
        await CreateIssuer(stranger);

        var result = await GetList(new GetListFilter { UserId = owner, PageSize = 10 });

        result.TotalCount.ShouldBe(1);
        result.Data.ShouldContain(d => d.Id == own.Id);
    }

    [Fact]
    public async Task Should_Return_Resolved()
    {
        var ratingId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.CreditRating);
        var sectorId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);
        var subSectorId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.SubSector);
        var trustRatingId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.TrustRating);
        var legalFormId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.LegalForm);
        var userId = SeedFixture.FakeUserId();

        var model = Faker.FakeModel<CreateRequest>(
            new MetadataFeatures.MetadataModel { Id = sectorId },
            new MetadataFeatures.MetadataModel { Id = ratingId });
        model.UserId = userId;
        model.SubSector = new MetadataFeatures.MetadataModel { Id = subSectorId };
        model.TrustRating = new MetadataFeatures.MetadataModel { Id = trustRatingId };
        model.LegalForm = new MetadataFeatures.MetadataModel { Id = legalFormId };
        await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        var result = await GetList(new GetListFilter { UserId = userId, PageSize = 10 });

        result.TotalCount.ShouldBe(1);
        result.Data.Single().Sector.ShouldNotBeNull();
        result.Data.Single().Sector!.Id.ShouldBe(sectorId);
        result.Data.Single().SubSector.ShouldNotBeNull();
        result.Data.Single().SubSector!.Id.ShouldBe(subSectorId);
        result.Data.Single().CreditRating.ShouldNotBeNull();
        result.Data.Single().CreditRating!.Id.ShouldBe(ratingId);
        result.Data.Single().TrustRating.ShouldNotBeNull();
        result.Data.Single().TrustRating!.Id.ShouldBe(trustRatingId);
        result.Data.Single().LegalForm.ShouldNotBeNull();
        result.Data.Single().LegalForm!.Id.ShouldBe(legalFormId);
    }

    [Fact]
    public async Task Should_Filter_By_Sector()
    {
        var userId = SeedFixture.FakeUserId();
        var wanted = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);
        var other = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);

        var model = Faker.FakeModel<CreateRequest>(new MetadataFeatures.MetadataModel { Id = wanted });
        model.UserId = userId;
        await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        var otherModel = Faker.FakeModel<CreateRequest>(new MetadataFeatures.MetadataModel { Id = other });
        otherModel.UserId = userId;
        await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(otherModel, CancellationToken.None));

        var result = await GetList(new GetListFilter { UserId = userId, SectorId = wanted, PageSize = 10 });

        result.TotalCount.ShouldBe(1);
        result.Data.ShouldAllBe(d => d.Sector!.Id == wanted);
    }

    [Fact]
    public async Task Should_Filter_By_Free_Text()
    {
        var userId = SeedFixture.FakeUserId();
        var name = $"FREETEXT_{Guid.NewGuid():N}";

        var sectorId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);
        var model = Faker.FakeModel<CreateRequest>(new MetadataFeatures.MetadataModel { Id = sectorId });
        model.UserId = userId;
        model.Name = name;
        await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));
        await CreateIssuer(userId);

        var result = await GetList(new GetListFilter { UserId = userId, FreeText = name, PageSize = 10 });

        result.TotalCount.ShouldBe(1);
        result.Data.Single().Name.ShouldBe(name);
    }

    [Fact]
    public async Task Should_Sort_By_Name_Ascending()
    {
        var userId = SeedFixture.FakeUserId();

        await CreateIssuer(userId);
        await CreateIssuer(userId);
        await CreateIssuer(userId);

        var result = await GetList(new GetListFilter { UserId = userId, SortBy = "Name", IsAscending = true, PageSize = 10 });

        result.Data.Select(d => d.Name).ShouldBeInOrder(SortDirection.Ascending);
    }
}
