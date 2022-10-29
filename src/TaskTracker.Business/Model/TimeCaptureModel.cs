namespace TaskTracker.Business.Model;

public class TimeCaptureModel
{
    public long TimeCaptureID;
    public WindowInformationModel WindowInformation { get; init; } = null!;
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
}
