using TaskTracker.Business.Model;

namespace TaskTracker.Business.Trackers;

public interface IWindowTracker
{
    WindowInformationModel GetWindowInformation();
}
