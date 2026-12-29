using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.IntegrationTests.Modules.Metadata.Services;
using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Models.Pagination;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Metadata;

[Collection(nameof(SeedFixture))]
public class ReorderTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{
    private readonly DataService _dataService = new(fixture);

    [Fact]
    public async Task Should_Reorder_Within_Type()
    {
        var seeded = await _dataService.SeedData(4, MetadataType.Currency);

        var original = await GetList(MetadataType.Currency);
        var reversed = Enumerable.Reverse(original).ToList();

        await Reorder(ToRequest(reversed));

        var result = await GetList(MetadataType.Currency);

        result.Select(row => row.Id).ShouldBe(reversed.Select(row => row.Id));
        result.Where(row => seeded.Any(s => s.Id == row.Id)).Select(row => row.Id)
            .ShouldBe(Enumerable.Reverse(seeded.Select(s => s.Id)));
    }

    [Fact]
    public async Task Should_Move_Last_To_First()
    {
        await _dataService.SeedData(5, MetadataType.Sector);

        var original = await GetList(MetadataType.Sector);
        var moved = original[..^1].Prepend(original[^1]).ToList();

        await Reorder(ToRequest(moved));

        var result = await GetList(MetadataType.Sector);

        result.Select(row => row.Id).ShouldBe(moved.Select(row => row.Id));
    }

    [Fact]
    public async Task Should_Not_Touch_Other_Types()
    {
        await _dataService.SeedData(3, MetadataType.Currency);
        await _dataService.SeedData(3, MetadataType.RiskRating);

        var ratings = (await GetList(MetadataType.RiskRating)).Select(row => row.Id).ToList();
        var reversed = Enumerable.Reverse(await GetList(MetadataType.Currency)).ToList();

        await Reorder(ToRequest(reversed));

        (await GetList(MetadataType.RiskRating)).Select(row => row.Id).ShouldBe(ratings);
    }

    [Fact]
    public async Task Should_Throw_On_Mixed_Types()
    {
        await _dataService.Create(MetadataType.Currency);
        await _dataService.Create(MetadataType.Sector);

        var mixed = (await GetList(MetadataType.Currency))
            .Concat(await GetList(MetadataType.Sector))
            .ToList();

        await Should.ThrowAsync<ValidationException>(() => Reorder(ToRequest(mixed)));
    }

    [Fact]
    public async Task Should_Throw_When_Id_Not_Found()
    {
        await _dataService.Create(MetadataType.Currency);

        await Should.ThrowAsync<BadRequestException>(() =>
            Reorder(new ReorderRequest
            {
                MetadataList = [new MetadataListModel { Id = int.MaxValue, Type = MetadataType.Currency }]
            }));
    }

    [Fact]
    public async Task Should_Throw_On_Duplicate_Ids()
    {
        var created = await _dataService.Create(MetadataType.Currency);

        await Should.ThrowAsync<ValidationException>(() =>
            Reorder(new ReorderRequest
            {
                MetadataList =
                [
                    new MetadataListModel { Id = created.Id, Type = MetadataType.Currency },
                    new MetadataListModel { Id = created.Id, Type = MetadataType.Currency }
                ]
            }));
    }

    [Fact]
    public async Task Should_Throw_On_Empty_MetadataList()
    {
        await Should.ThrowAsync<ValidationException>(() => Reorder(new ReorderRequest()));
    }

    [Fact]
    public async Task Should_Throw_Conflict_When_Partial_Reorder_Collides_With_Existing_Priority()
    {
        await _dataService.Create(MetadataType.Currency);
        var second = await _dataService.Create(MetadataType.Currency);

        await Should.ThrowAsync<ConflictException>(() =>
            Reorder(new ReorderRequest
            {
                MetadataList = [new MetadataListModel { Id = second.Id, Type = MetadataType.Currency }]
            }));
    }

    private Task Reorder(ReorderRequest request) =>
        Fixture.ExecuteScopeAsync(async sp => await sp.GetRequiredService<ReorderHandler>()
            .Handle(request, CancellationToken.None));

    private async Task<List<MetadataListModel>> GetList(MetadataType type) =>
        (await Fixture.UseServiceAsync<GetListHandler, PageDataResponse<MetadataListModel>>(svc =>
            svc.Handle(new GetListFilter { Type = type, PageSize = 0 }, CancellationToken.None))).Data;

    private static ReorderRequest ToRequest(List<MetadataListModel> rows) => new()
    {
        MetadataList = rows.Select(row => new MetadataListModel
        {
            Id = row.Id,
            Type = row.Type,
            Name = row.Name
        }).ToArray()
    };
}
