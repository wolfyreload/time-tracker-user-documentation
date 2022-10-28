using TaskTracker.Database.Model;

namespace TaskTracker.Business.Model;

public class TimeCaptureModel
{
    public long TimeCaptureID;
    public WindowInformationModel WindowInformation { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}