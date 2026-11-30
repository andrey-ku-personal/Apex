using InstrumentMetadataFeatures = Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using Apex.Portfolio.Features.Modules.Issuers.Details;
using Apex.Shared.Models.Pagination;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Issuers.Details;

[Collection(nameof(SeedFixture))]
public class GetListTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    private async Task<IssuerModel> CreateIssuer(string userId)
    {
        var sectorId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);

        var model = Faker.FakeModel<CreateRequest>(new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = sectorId });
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
        var result = await GetList(new GetListFilter { UserId = SliceFixture.FakeUserId() });

        result.ShouldNotBeNull();
        result.TotalCount.ShouldBe(0);
        result.Data.ShouldBeEmpty();
    }

    [Fact]
    public async Task Should_List_Only_Own_Issuers()
    {
        var owner = SliceFixture.FakeUserId();
        var stranger = SliceFixture.FakeUserId();

        var own = await CreateIssuer(owner);
        await CreateIssuer(stranger);

        var result = await GetList(new GetListFilter { UserId = owner, PageSize = 10 });

        result.TotalCount.ShouldBe(1);
        result.Data.ShouldContain(d => d.Id == own.Id);
    }

    [Fact]
    public async Task Should_Return_Resolved_Sector_And_Rating()
    {
        var ratingId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Rating);
        var sectorId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);
        var userId = SliceFixture.FakeUserId();

        var model = Faker.FakeModel<CreateRequest>(
            new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = sectorId },
            new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = ratingId });
        model.UserId = userId;
        await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        var result = await GetList(new GetListFilter { UserId = userId, PageSize = 10 });

        result.TotalCount.ShouldBe(1);
        result.Data.Single().Sector.ShouldNotBeNull();
        result.Data.Single().Sector!.Id.ShouldBe(sectorId);
        result.Data.Single().Rating.ShouldNotBeNull();
        result.Data.Single().Rating!.Id.ShouldBe(ratingId);
    }

    [Fact]
    public async Task Should_Filter_By_Sector()
    {
        var userId = SliceFixture.FakeUserId();
        var wanted = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);
        var other = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);

        var model = Faker.FakeModel<CreateRequest>(new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = wanted });
        model.UserId = userId;
        await Fixture.UseServiceAsync<CreateHandler, IssuerModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        var otherModel = Faker.FakeModel<CreateRequest>(new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = other });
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
        var userId = SliceFixture.FakeUserId();
        var name = $"FREETEXT_{Guid.NewGuid():N}";

        var sectorId = await Fixture.CreateAttribute(Domain.Enums.MetadataType.Sector);
        var model = Faker.FakeModel<CreateRequest>(new InstrumentMetadataFeatures.InstrumentMetadataModel { Id = sectorId });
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
        var userId = SliceFixture.FakeUserId();

        await CreateIssuer(userId);
        await CreateIssuer(userId);
        await CreateIssuer(userId);

        var result = await GetList(new GetListFilter { UserId = userId, SortBy = "Name", IsAscending = true, PageSize = 10 });

        result.Data.Select(d => d.Name).ShouldBeInOrder(SortDirection.Ascending);
    }
}
