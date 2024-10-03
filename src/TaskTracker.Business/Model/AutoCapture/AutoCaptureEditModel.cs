namespace TaskTracker.Business.Model.AutoCapture;

public class AutoCaptureEditModel
{
    public int AutoCaptureID { get; set; }
    public string? ApplicationName { get; set; }
    public string? WindowName { get; set; }
    public string? ClientName { get; set; }
    public string? ProjectName { get; set; }
    public string? ActivityName { get; set; }
    public string? TicketNumber { get; set; }
    public string? Description { get; set; }
    public string? FromDate { get; set; }
}
