namespace Apex.Portfolio.Features.IntegrationTests.Modules;

public abstract class BaseTests<TFixture>(TFixture fixture) : IAsyncLifetime
    where TFixture : SliceFixture
{
    protected TFixture Fixture => fixture;

    public virtual Task InitializeAsync() => fixture.InitializeAsync();
    public virtual Task DisposeAsync() => Task.CompletedTask;
}
