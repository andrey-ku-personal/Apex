using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Metadata;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Metadata;

public static class Faker
{
    public static T FakeModel<T>(MetadataType? type = null, int id = 0) where T : MetadataModel, new() => new Bogus.Faker<T>()
        .RuleFor(m => m.Id, _ => id)
        .RuleFor(m => m.Type, f => type ?? f.PickRandom<MetadataType>())
        .RuleFor(m => m.Name, f => $"ATTR_{f.Random.String2(10, "ABCDEFGHIJKLMNOPQRSTUVWXYZ")}")
        .RuleFor(m => m.Priority, f => f.Random.Int(1, 100))
        .Generate();
}
