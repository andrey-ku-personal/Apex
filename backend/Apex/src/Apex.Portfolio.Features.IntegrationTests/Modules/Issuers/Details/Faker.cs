using Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;
using Apex.Portfolio.Features.Modules.Issuers.Details;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Issuers.Details;

public static class Faker
{
    public static T FakeModel<T>(InstrumentMetadataModel? sector = null, InstrumentMetadataModel? rating = null)where T : IssuerModel, new()
        => new Bogus.Faker<T>()
        .RuleFor(m => m.Id, _ => 0)
        .RuleFor(m => m.UserId, _ => SliceFixture.FakeUserId())
        .RuleFor(m => m.Name, f => $"ISSUER_{f.Random.String2(10, "ABCDEFGHIJKLMNOPQRSTUVWXYZ")}")
        .RuleFor(m => m.Sector, _ => sector)
        .RuleFor(m => m.Rating, _ => rating)
        .Generate();
}
