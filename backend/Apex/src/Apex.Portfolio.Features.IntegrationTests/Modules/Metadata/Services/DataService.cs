using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Metadata;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Metadata.Services;

public class DataService(SliceFixture fixture)
{
    public async Task<MetadataModel> Create(MetadataType? type = null, string? name = null)
    {
        var model = Faker.FakeModel<CreateRequest>(type);

        if (name is not null)
            model.Name = name;

        return await fixture.UseServiceAsync<CreateHandler, MetadataModel>(svc =>
            svc.Handle(model, CancellationToken.None));
    }

    public async Task<List<MetadataModel>> SeedData(int count, MetadataType? type = null)
    {
        var created = new List<MetadataModel>();

        for (var i = 0; i < count; i++)
            created.Add(await Create(type));

        return created;
    }
}
