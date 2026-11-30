using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.InstrumentMetadata.Details.Services;

public class DataService(SliceFixture fixture)
{
    public async Task<InstrumentMetadataModel> Create(MetadataType? type = null, string? name = null)
    {
        var model = Faker.FakeModel<CreateRequest>(type);

        if (name is not null)
            model.Name = name;

        return await fixture.UseServiceAsync<CreateHandler, InstrumentMetadataModel>(svc =>
            svc.Handle(model, CancellationToken.None));
    }

    public async Task<List<InstrumentMetadataModel>> SeedData(int count, MetadataType? type = null)
    {
        var created = new List<InstrumentMetadataModel>();

        for (var i = 0; i < count; i++)
            created.Add(await Create(type));

        return created;
    }
}
