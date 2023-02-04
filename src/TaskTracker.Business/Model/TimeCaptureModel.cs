namespace TaskTracker.Business.Model;

public class TimeCaptureModel
{
    public long TimeCaptureID;
    public WindowInformationModel WindowInformation { get; init; } = null!;
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
    public int? ActivityID { get; set; }
    public int TicketNumberID { get; set; }
    public int DescriptionID { get; set; }
}
