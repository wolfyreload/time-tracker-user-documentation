using TaskTracker.Business.Model;

namespace TaskTracker.Business.Trackers;

public class LinuxWindowTracker : IWindowTracker
{
    public WindowInformationModel GetWindowInformation()
    {
        var model = new WindowInformationModel()
        {
            ApplicationPath = "UNKNOWN",
            WindowTitle = "UNKNOWN",
            Screenshot = null
        };

        return model;
    }
}
