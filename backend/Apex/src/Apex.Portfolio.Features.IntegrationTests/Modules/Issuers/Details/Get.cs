using Apex.Portfolio.Features.Modules.Issuers.Details;
using Apex.Shared.Core.Exceptions;
using Shouldly;

namespace Apex.Portfolio.Features.IntegrationTests.Modules.Issuers.Details;

[Collection(nameof(SeedFixture))]
public class GetTests(SeedFixture fixture) : BaseTests<SeedFixture>(fixture)
{

    [Fact]
    public async Task Should_Return_Issuer_By_Id()
    {
        var created = await Fixture.CreateIssuer();

        var result = await Fixture.UseServiceAsync<GetHandler, IssuerModel>(svc =>
            svc.Handle(new IssuerQuery { Id = created.Id, UserId = created.UserId }, CancellationToken.None));

        result.ShouldNotBeNull();
        result.Name.ShouldBe(created.Name);
        result.Sector.ShouldNotBeNull();
        result.Sector.Name.ShouldNotBeEmpty();
    }

    [Fact]
    public async Task Should_Throw_Not_Found_For_Missing_Id()
    {
        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, IssuerModel>(svc =>
                svc.Handle(new IssuerQuery { Id = int.MaxValue, UserId = SliceFixture.FakeUserId() }, CancellationToken.None)));
    }

    [Fact]
    public async Task Should_Throw_Not_Found_For_Foreign_User()
    {
        var created = await Fixture.CreateIssuer();

        await Should.ThrowAsync<NotFoundException>(() =>
            Fixture.UseServiceAsync<GetHandler, IssuerModel>(svc =>
                svc.Handle(new IssuerQuery { Id = created.Id, UserId = SliceFixture.FakeUserId() }, CancellationToken.None)));
    }
}
