namespace TaskTracker.Business.Model.TimeCapture;

public class TimeCaptureEditModel
{
    public long StartTimeCaptureID { get; set; }
    public long EndTimeCaptureID { get; set; }
    public string ClientName { get; set; } = null!;
    public string ProjectName { get; set; } = null!;
    public string ActivityName { get; set; } = null!;
    public string TicketNumber { get; set; } = null!;
    public string Description { get; set; } = null!;
}
