using Microsoft.Extensions.DependencyInjection;
using TaskTracker.Business;

namespace TaskTracker.API.Test.IntegrationTests;

public class ScratchPadIntegrationTest : BaseIntegrationTest
{
    private HourglassIntegrationService _service;

    [SetUp]
    public void Setup()
    {
        BaseSetup();
        var service = _scope.ServiceProvider.GetService<HourglassIntegrationService>();
        _service = service ?? throw new NullReferenceException("Service not found");
    }

    [Test]
    //[Ignore("Comment out to tinker")]
    public void ScratchPad()
    {
        var data = _service.ImportHourglassProjectData().Result;
    }
}