namespace TaskTracker.Business.Model.TimeCapture;

public class TimeCaptureEditModel
{
    public long StartTimeCaptureID { get; set; }
    public long EndTimeCaptureID { get; set; }
    public string? ClientName { get; set; }
    public string? ProjectName { get; set; }
    public string? ActivityName { get; set; }
    public string? TicketNumber { get; set; }
    public string? Description { get; set; }
}
