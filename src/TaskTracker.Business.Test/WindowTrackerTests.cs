using TaskTracker.Business.Trackers;

namespace TaskTracker.Business.Test;

public class Tests
{
    [SetUp]
    public void Setup()
    {
        GlobalConfigurationSettings.UserDataPath = "/tmp";
    }

    [Test]
    public void TestWindowTrackingOnX11Linux()
    {
        var windowTracker = new LinuxWindowTracker();
        var windowInformation = windowTracker.GetWindowInformation();

        Assert.That(windowInformation.Screenshot, Is.Not.EqualTo(null));
        Assert.That(windowInformation.WindowTitle, Is.Not.EqualTo("UNKNOWN"));
        Assert.That(windowInformation.ApplicationPath, Is.Not.EqualTo("UNKNOWN"));
    }

    [Test]
    public void TestScreenshotOnWaylandLinux()
    {
        var windowTracker = new LinuxWaylandWindowTracker();
        var windowInformation = windowTracker.GetWindowInformation();

        Assert.That(windowInformation.Screenshot, Is.Not.EqualTo(null));
        Assert.That(windowInformation.WindowTitle, Is.Not.EqualTo("UNKNOWN"));
        Assert.That(windowInformation.ApplicationPath, Is.Not.EqualTo("UNKNOWN"));
    }
}
