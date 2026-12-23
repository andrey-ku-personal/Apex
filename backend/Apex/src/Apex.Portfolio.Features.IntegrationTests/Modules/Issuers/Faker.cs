using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Portfolio.Features.Modules.Issuers;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Issuers;

public static class Faker
{
    public static T FakeModel<T>(MetadataModel? sector = null, MetadataModel? creditRating = null)where T : IssuerModel, new()
        => new Bogus.Faker<T>()
        .RuleFor(m => m.Id, _ => 0)
        .RuleFor(m => m.UserId, _ => SeedFixture.FakeUserId())
        .RuleFor(m => m.Name, f => $"ISSUER_{f.Random.String2(10, "ABCDEFGHIJKLMNOPQRSTUVWXYZ")}")
        .RuleFor(m => m.Sector, _ => sector)
        .RuleFor(m => m.CreditRating, _ => creditRating)
        .Generate();
}
