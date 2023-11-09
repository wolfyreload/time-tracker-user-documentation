using TaskTracker.Business.Helpers;

namespace TaskTracker.Business.Test;

public class TelemetryHelperTests
{
    [SetUp]
    public void Setup() { }

    [Test]
    public void TestGetMacAddress()
    {
        var macAddress = TelemetryHelper.GetDefaultMacAddress();
        Assert.That(macAddress, Does.Not.StartWith("00000000"));
    }
    
    [Test]
    public void TestGetTimezoneName()
    {
        var region = TelemetryHelper.GetTimeZoneName();
        Assert.That(region, Is.EqualTo("South Africa Standard Time"));
        
    }
}