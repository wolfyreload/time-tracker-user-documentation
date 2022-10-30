namespace TaskTracker.Business.Trackers;

public class LinuxIdleTracker : IIdleTracker
{
    public bool IsUserIdle()
    {
        return false;
    }
}
