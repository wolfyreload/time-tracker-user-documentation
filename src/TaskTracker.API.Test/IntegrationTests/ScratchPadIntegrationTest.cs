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
        
        GlobalConfigurationSettings.RoundByMinutes = 15;
        GlobalConfigurationSettings.RoundUpMinutes = 7;
    }

    [Test]
    //[Ignore("Comment out to tinker")]
    public void ScratchPad()
    {
        _service.CaptureHourglassTimeForDay(new DateTime(2025, 6, 9));
    }
}