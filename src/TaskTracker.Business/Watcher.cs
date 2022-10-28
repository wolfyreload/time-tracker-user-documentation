using TaskTracker.Business.Model;

namespace TaskTracker.Business;

public static class Watcher
{
    public static void Start()
    {
        Task.Run(() =>
        {
            var startTime = DateTime.Now;
            WindowInformationModel? oldWindowInformation = null;
            while (true)
            {
                var newWindowInformation = WindowsWindowTracker.GetWindowInformation();
                if (!Equals(newWindowInformation, oldWindowInformation))
                {
                    var endTime = DateTime.Now;
                }
                Thread.Sleep(60 * 1000);
                oldWindowInformation = newWindowInformation;
            }
    
        });
    }
}