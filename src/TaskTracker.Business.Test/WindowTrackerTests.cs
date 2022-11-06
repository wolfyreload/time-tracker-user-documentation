using TaskTracker.Business.Trackers;

namespace TaskTracker.Business.Test;

public class Tests
{
    [SetUp]
    public void Setup() { }

    [Test]
    public void TestScreenshotOnLinux()
    {
        var windowTracker = new LinuxWindowTracker();
        var windowInformation = windowTracker.GetWindowInformation();

        Assert.That(windowInformation.Screenshot, Is.Not.EqualTo(null));
    }
}
