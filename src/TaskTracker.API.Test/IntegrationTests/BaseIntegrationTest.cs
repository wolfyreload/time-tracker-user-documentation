using Microsoft.Extensions.DependencyInjection;

namespace TaskTracker.API.Test.IntegrationTests;

public class BaseIntegrationTest : IDisposable
{
    protected IntegrationTestWebApplicationFactory _factory;
    protected IServiceScope _scope;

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
