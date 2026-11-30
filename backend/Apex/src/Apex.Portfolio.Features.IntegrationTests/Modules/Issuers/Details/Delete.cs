using Apex.Portfolio.Domain.Enums;
using Apex.Portfolio.Features.Modules.Issuers.Details;
using Apex.Shared.Core.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using BondsFaker = Apex.Portfolio.Features.IntegrationTests.Modules.Bonds.Details.Faker;
using BondsFeatures = Apex.Portfolio.Features.Modules.Bonds.Details;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Issuers.Details;

[Collection(nameof(SeedFixture))]
public class DeleteTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    private Task Delete(IssuerQuery query) =>
        Fixture.ExecuteScopeAsync(async sp => await sp.GetRequiredService<DeleteHandler>()
            .Handle(query, CancellationToken.None));

    [Fact]
    public async Task Should_Throw_Not_Found_When_Delete_Missing_Id()
    {
        await Should.ThrowAsync<NotFoundException>(() =>
            Delete(new IssuerQuery { Id = int.MaxValue, UserId = SliceFixture.FakeUserId() }));
    }

    [Fact]
    public async Task Should_Delete_Issuer()
    {
        var created = await Fixture.CreateIssuer();

        await Delete(new IssuerQuery { Id = created.Id, UserId = created.UserId });

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, IssuerModel>(svc =>
                svc.Handle(new IssuerQuery { Id = created.Id, UserId = created.UserId }, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Throw_When_Delete_Issuer_Used_By_Bond()
    {
        var userId = SliceFixture.FakeUserId();
        var issuer = await Fixture.CreateIssuer(userId);
        var currency = await Fixture.CreateAttribute(MetadataType.Currency);
        var frequency = await Fixture.CreateAttribute(MetadataType.PaymentFrequency);

        var model = BondsFaker.FakeModel<BondsFeatures.CreateRequest>(currency, frequency, issuer);
        model.UserId = userId;
        await Fixture.UseServiceAsync<BondsFeatures.CreateHandler, BondsFeatures.BondModel>(svc =>
            svc.Handle(model, CancellationToken.None));

        await Should.ThrowAsync<ConflictException>(() =>
            Delete(new IssuerQuery { Id = issuer.Id, UserId = userId }));
    }

    [Fact]
    public async Task Should_Throw_Not_Found_For_Foreign_User()
    {
        var created = await Fixture.CreateIssuer();

        await Should.ThrowAsync<NotFoundException>(() =>
            Delete(new IssuerQuery { Id = created.Id, UserId = SliceFixture.FakeUserId() }));
    }
}
