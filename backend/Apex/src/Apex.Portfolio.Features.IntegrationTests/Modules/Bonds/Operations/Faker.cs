using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Bonds.Operations;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Operations;

public static class Faker
{
    public static T FakeOperation<T>(string bondTicker, string userId, OperationType type) where T : BondOperationModel, new() => new Bogus.Faker<T>()
        .RuleFor(o => o.BondTicker, _ => bondTicker)
        .RuleFor(o => o.UserId, _ => userId)
        .RuleFor(o => o.Type, _ => type)
        .RuleFor(o => o.Date, f => DateTime.SpecifyKind(f.Date.Past(2), DateTimeKind.Utc))
        .RuleFor(o => o.Count, f => f.Random.Int(1, 1000))
        .RuleFor(o => o.Price, f => Math.Round(f.Random.Decimal(1, 100_000), 2))
        .RuleFor(o => o.Commission, f => Math.Round(f.Random.Decimal(0, 500), 2))
        .Generate();
}
