using Microsoft.Extensions.DependencyInjection;

// ReSharper disable InconsistentNaming

namespace TaskTracker.API.Test.IntegrationTests;

public abstract class BaseIntegrationTest : IDisposable
{
    protected IntegrationTestWebApplicationFactory _factory;
    protected IServiceScope _scope = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _factory = new IntegrationTestWebApplicationFactory();
    }

    protected void BaseSetup()
    {
        _scope = _factory.Services.CreateScope();
    }

    [TearDown]
    public void BaseTearDown()
    {
        _scope?.Dispose();
    }

    public void Dispose()
    {
        _factory.Dispose();
    }
}
